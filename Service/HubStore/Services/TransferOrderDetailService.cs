using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Newtonsoft.Json;
using Service.HubStore.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Service.HubStore.Services
{
    public class TransferOrderDetailService : BaseService<TransferOrderDetail>, ITransferOrderDetailService
    {

        private readonly IRequestService _requestService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IItemCostService _itemCostService;

        private readonly IStockInHeaderService _stockInHeaderService;
        //private readonly IStockInDetailService _stockInDetailService;


        public TransferOrderDetailService(IRepository<TransferOrderDetail> repository, IRequestService requestService, IItemService itemService,
            IPackageService packageService, IShipmentTypeService shipmentTypeService, IBranchService branchService,
            ITransferOrderHeaderService transferOrderHeaderService, IStockInHeaderService stockInHeaderService,
            //IStockInDetailService stockInDetailService ,
            IItemCurrentBalanceService itemCurrentBalanceService, IItemCostService itemCostService) : base(repository)
        {
            _itemCostService = itemCostService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _shipmentTypeService = shipmentTypeService;
            _branchService = branchService;
            _packageService = packageService;
            _itemService = itemService;
            _requestService = requestService;
            _repository = repository;

            _stockInHeaderService = stockInHeaderService;
            //_stockInDetailService = stockInDetailService;
        }


        public List<TransferOrderDetailsDto> GetRequestDetails(int id)
        {
            var details = _requestService.Request_GetRequest(id, 24).ToCollection<TransferOrderDetailsDto>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (from order in details
                           join item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId)) on order.ItemId equals item.BaseId
                           select new TransferOrderDetailsDto
                           {
                               ItemId = order.ItemId,
                               InQuantity = order.InQuantity,
                               Price = order.Price,
                               Quantity = order.Quantity,
                               RemarksArab = order.RemarksArab,
                               RemarksEng = order.RemarksEng,
                               Serial = order.Serial,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               ItemCostPrice = 0

                           }).ToList();
            return Details;
        }


        public IEnumerable<TransferOrderDetailsDto> GetTransferOrderDetails(int id, string userId)
        {

            #region GetPendingRequestsStockOut

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                x.Step == 19 && x.Status == 31 && x.UserId == userId &&
                (x.RequestDefId == 15 || x.RequestDefId == 16)).ToList();

            var stockHeaders = new List<StockOutHeader>();
            var stockDetails = new List<StockOutDetail>();


            foreach (var item in req)
            {
                if (item.RequestDefId == 15)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockOutHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 16)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockOutDetail>(item.RequestContent);
                    stockDetail.StockOutHeaderId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }
            }

            var models = from head in stockHeaders.Where(x => x.TransferOrderId == id)
                         join detail in stockDetails on head.BaseId equals detail.StockOutHeaderId
                         group new { head, detail } by new { detail.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             OutQuantity = g.Sum(x => x.detail.Quantity)
                         };

            #endregion



            var details = from transferOrderDetail in _repository.GetAll().AsQueryable().Where(x => x.TransferOrderId == id).Where(x => x.OutQuantity < x.Quantity)
                          from transferHeader in _transferOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == transferOrderDetail.TransferOrderId)
                          from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == transferOrderDetail.ItemId)
                          from itemCost in _itemCostService.GetAll().AsQueryable().Where(x => x.ItemId == item.BaseId && x.BranchId == transferHeader.FromBranchId)
                          select new TransferOrderDetailsDto
                          {
                              BaseId = transferOrderDetail.BaseId,
                              InQuantity = transferOrderDetail.InQuantity,
                              ItemCostPrice = itemCost.CostValue,
                              ItemId = transferOrderDetail.ItemId,
                              ItemName = item.NameArab,
                              ItemNameEng = item.NameEng,
                              OutQuantity = transferOrderDetail.OutQuantity,
                              Price = transferOrderDetail.Price,
                              Quantity = transferOrderDetail.Quantity,
                              RemarksArab = transferOrderDetail.RemarksArab,
                              Serial = transferOrderDetail.Serial,
                              TransferOrderId = transferOrderDetail.TransferOrderId,
                              TransferReceiptId = transferHeader.ReceiptId,
                              NoVat = item.NoVat,
                              BranchId = transferHeader.FromBranchId
                          };

            var balanceCount = CheckBalanceCount(details.Select(x => new CurrentBalanceBalanceCountDto
            {
                ItemId = x.ItemId,
                BranchId = x.BranchId,
                ConsumerPrice = x.ConsumerPrice,
                BatchNumber = x.BatchNumber
            }).ToList());


            var data = (from currenttransfer in details.AsEnumerable()
                        from balance in balanceCount.currentBalances.Where(x => x.BranchId == currenttransfer.BranchId && x.ItemId == currenttransfer.ItemId)
                        from prev in models.AsEnumerable().Where(x => x.ItemId == currenttransfer.ItemId).DefaultIfEmpty()
                        select new TransferOrderDetailsDto
                        {
                            BaseId = currenttransfer.BaseId,
                            InQuantity = currenttransfer.InQuantity,
                            ItemCostPrice = currenttransfer.ItemCostPrice,
                            ItemId = currenttransfer.ItemId,
                            ItemName = currenttransfer.ItemName,
                            ItemNameEng = currenttransfer.ItemNameEng,
                            OutQuantity = prev == null ? (currenttransfer.Quantity - currenttransfer.OutQuantity) : (currenttransfer.Quantity - prev.OutQuantity - currenttransfer.OutQuantity),
                            Price = currenttransfer.Price,
                            Quantity = currenttransfer.Quantity,
                            RemarksArab = currenttransfer.RemarksArab,
                            Serial = currenttransfer.Serial,
                            TransferOrderId = currenttransfer.TransferOrderId,
                            TransferReceiptId = currenttransfer.TransferReceiptId,
                            ExpireDate = balance.BalanceCounter == 1 ? balance.ExpireDate : null,
                            BatchNumber = balance.BalanceCounter == 1 ? balance.BatchNumber : null,
                            BalanceCounter = balance.BalanceCounter,
                            AllBalancesOnlyOne = balanceCount.oneBalance,
                            NoVat = currenttransfer.NoVat,
                            ConsumerPrice = balance.ConsumerPrice
                        }).Where(x => x.OutQuantity > 0);
            return data;
        }


        public (List<CurrentBalanceBalanceCountDto> currentBalances, bool oneBalance) CheckBalanceCount(List<CurrentBalanceBalanceCountDto> list)
        {
            var oneBalanceResponse = false;
            var data = (from current in _itemCurrentBalanceService.GetAll().Where(n => n.BalanceQuantity > 0).AsEnumerable()
                        join sellOrder in list on new { current.ItemId, current.BranchId } equals new { sellOrder.ItemId, sellOrder.BranchId }
                        group new { current, sellOrder } by new { current.ItemId, current.BranchId } into g
                        select new CurrentBalanceBalanceCountDto
                        {
                            ItemId = g.Key.ItemId,
                            BranchId = g.Key.BranchId,
                            BalanceCounter = g.Select(x => x.current.ItemId).Count(),
                        }).ToList();

            var onlyOneBalance = (from d1 in data.Where(x => x.BalanceCounter == 1)
                                  from current in _itemCurrentBalanceService.GetAll().AsEnumerable().Where(x => x.ItemId == d1.ItemId && x.BranchId == d1.BranchId && x.BalanceQuantity > 0)
                                  select new CurrentBalanceBalanceCountDto
                                  {
                                      ExpireDate = current.ExpireDate,
                                      BatchNumber = current.BatchNumber,
                                      BranchId = current.BranchId,
                                      ItemId = current.ItemId,
                                      ConsumerPrice = current.ConsumerPrice
                                  });
            DateTime date = new DateTime().AddYears(10);
            var finalData = (from d1 in data
                             from d2 in onlyOneBalance.Where(x => x.ItemId == d1.ItemId).DefaultIfEmpty()
                             select new CurrentBalanceBalanceCountDto
                             {
                                 ExpireDate = d2 == null ? date : d2.ExpireDate,
                                 BatchNumber = d2 == null ? null : d2.BatchNumber,
                                 BranchId = d1.BranchId,
                                 ItemId = d1.ItemId,
                                 BalanceCounter = d1.BalanceCounter,
                                 ConsumerPrice = d2 == null ? 0 : d2.ConsumerPrice
                             }).ToList();

            var listItemsCount = list.Select(x => x.ItemId).Count();
            var oneBalanceItems = finalData.Where(x => x.BalanceCounter == 1).Count();

            if (listItemsCount == oneBalanceItems)
            {
                oneBalanceResponse = true;
            }
            return (finalData, oneBalanceResponse);
        }

        public IQueryable<TransferOrderDetailsVm> GetTransferOrderDetailsById(int id)
        {
            var detail = _repository.GetAll().AsQueryable().Where(s => s.TransferOrderId == id).Select(x =>
               new TransferOrderDetailsVm
               {
                   BaseId = x.BaseId,
                   ItemName = x.Item.NameEng,
                   TransferOrderId = x.TransferOrderId,
                   ItemId = x.ItemId,
                   CostPrice = x.CostPrice,
                   InQuantity = x.InQuantity,
                   OutQuantity = x.OutQuantity,
                   Price = x.Price,
                   Quantity = x.Quantity,
                   Serial = x.Serial,
                   RemarksArab = x.RemarksArab,
                   RemarksEng = x.RemarksEng
               });

            return detail;
        }

        public IEnumerable<TransferOrderDetailsDto> GetTransferOrderDetailsForEdit(int id, string userId, int RequestId)
        {
            #region GetPendingRequestsStockOut

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                x.Step == 19 && x.Status == 31 && x.UserId == userId &&
                (x.RequestDefId == 15 || x.RequestDefId == 16) && x.RequestId != RequestId).ToList();

            var stockHeaders = new List<StockOutHeader>();
            var stockDetails = new List<StockOutDetail>();


            foreach (var item in req)
            {
                if (item.RequestDefId == 15)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockOutHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 16)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockOutDetail>(item.RequestContent);
                    stockDetail.StockOutHeaderId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }


            }

            var models = from head in stockHeaders.Where(x => x.TransferOrderId == id)
                         join detail in stockDetails on head.BaseId equals detail.StockOutHeaderId
                         group new { head, detail } by new { detail.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             OutQuantity = g.Sum(x => x.detail.Quantity)
                         };



            var requestDetails = _requestService.Request_GetRequest(RequestId, 16).ToCollection<StockOutDetail>().AsEnumerable();

            var reqD = from rq in requestDetails
                       group new { rq } by new { rq.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.rq.Quantity),
                           BonusQuantity = g.Sum(r => r.rq.BonusQuantity)
                       };

            #endregion


            var details = from transferOrderDetail in _repository.GetAll().AsQueryable().Where(x => x.TransferOrderId == id).Where(x => x.OutQuantity < x.Quantity)
                          join transferHeader in _transferOrderHeaderService.GetAll().AsQueryable() on transferOrderDetail.TransferOrderId equals transferHeader.BaseId
                          join item in _itemService.GetAll().AsQueryable() on transferOrderDetail.ItemId equals item.BaseId
                          join itemCost in _itemCostService.GetAll().AsQueryable() on item.BaseId equals itemCost.ItemId
                          select new TransferOrderDetailsDto
                          {
                              BaseId = transferOrderDetail.BaseId,
                              InQuantity = transferOrderDetail.InQuantity,
                              ItemCostPrice = itemCost.CostValue,
                              ItemId = transferOrderDetail.ItemId,
                              ItemName = item.NameArab,
                              ItemNameEng = item.NameEng,
                              OutQuantity = transferOrderDetail.Quantity - transferOrderDetail.OutQuantity,
                              Price = transferOrderDetail.Price,
                              Quantity = transferOrderDetail.Quantity,
                              RemarksArab = transferOrderDetail.RemarksArab,
                              Serial = transferOrderDetail.Serial,
                              TransferOrderId = transferOrderDetail.TransferOrderId,
                              TransferReceiptId = transferHeader.ReceiptId,
                              NoVat = item.NoVat,
                              BranchId = transferHeader.FromBranchId
                          };

            var balanceCount = CheckBalanceCount(details.Select(x => new CurrentBalanceBalanceCountDto
            {
                ItemId = x.ItemId,
                BranchId = x.BranchId,
                ConsumerPrice = x.ConsumerPrice,
                BatchNumber = x.BatchNumber
            }).ToList());

            var data = (from currenttransfer in details.AsEnumerable()
                        from balance in balanceCount.currentBalances.Where(x => x.BranchId == currenttransfer.BranchId && x.ItemId == currenttransfer.ItemId)
                        from prev in models.AsEnumerable().Where(x => x.ItemId == currenttransfer.ItemId).DefaultIfEmpty()
                        from request in reqD.AsEnumerable().Where(x => x.ItemId == currenttransfer.ItemId).DefaultIfEmpty()
                        select new TransferOrderDetailsDto
                        {
                            BaseId = currenttransfer.BaseId,
                            InQuantity = currenttransfer.InQuantity,
                            ItemCostPrice = currenttransfer.ItemCostPrice,
                            ItemId = currenttransfer.ItemId,
                            ItemName = currenttransfer.ItemName,
                            ItemNameEng = currenttransfer.ItemNameEng,
                            OutQuantity = currenttransfer.OutQuantity - (prev == null ? 0 : prev.OutQuantity) - (request == null ? 0 : request.Quantity),
                            Price = currenttransfer.Price,
                            Quantity = currenttransfer.Quantity,
                            RemarksArab = currenttransfer.RemarksArab,
                            Serial = currenttransfer.Serial,
                            TransferOrderId = currenttransfer.TransferOrderId,
                            TransferReceiptId = currenttransfer.TransferReceiptId,
                            ExpireDate = balance.BalanceCounter == 1 ? balance.ExpireDate : null,
                            BatchNumber = balance.BalanceCounter == 1 ? balance.BatchNumber : null,
                            BalanceCounter = balance.BalanceCounter,
                            AllBalancesOnlyOne = balanceCount.oneBalance,
                            NoVat = currenttransfer.NoVat,
                            ConsumerPrice = balance.ConsumerPrice
                        }).Where(x => x.OutQuantity > 0);
            return data;
        }



        public IQueryable<ItemTransferOrderVm> GetItemsForTransferOrder(DateTime SoDocDate, int BranchId, string userId)
        {
            if (BranchId == 0)
            {
                return new List<ItemTransferOrderVm>().AsQueryable();
            }

            else
            {
                #region   كمية اوطلب شراء سابقة لم يتم صرفها 

                var prevTransferOrders = from transferOrder in _transferOrderHeaderService.GetAll().AsQueryable().Where(x => x.TransferOrderStatusId == 0 && x.FromBranchId == BranchId)
                                         from transferDetail in _repository.GetAll().AsQueryable().Where(x => x.TransferOrderId == transferOrder.BaseId)
                                         select new
                                         {
                                             ItemId = transferDetail.ItemId,
                                             TransferQty = (transferDetail.Quantity - transferDetail.OutQuantity),
                                         };

                #endregion

                var data = from item in _itemService.GetAll().AsQueryable()
                           join itemCurrentBalance in (
                                   (from currentBalance in _itemCurrentBalanceService.GetAll().AsQueryable().Where(x => x.BranchId == BranchId)
                                    from itemCost in _itemCostService.GetAll().AsQueryable().Where(x => x.ItemId == currentBalance.ItemId && x.BranchId == BranchId).DefaultIfEmpty()
                                    group currentBalance by new { currentBalance.ItemId, currentBalance.BranchId, itemCost.CostValue, currentBalance.ConsumerPrice } into g
                                    select new
                                    {
                                        g.Key.ItemId,
                                        balance = (int?)g.Sum(p => p.BalanceQuantity),
                                        CostPrice = g.Key.CostValue,
                                        ConsumerPrice = g.Key.ConsumerPrice
                                    })) on new { BaseId = item.BaseId } equals new { BaseId = itemCurrentBalance.ItemId } into
                               itemCurrentBalanceList
                           from itemCurrentBalance in itemCurrentBalanceList.DefaultIfEmpty()
                           join
                               transfer in (
                               from transferDetail in prevTransferOrders
                               group new { transferDetail } by new { TransItemId = transferDetail.ItemId } into g
                               select new { ItemId = g.Key.TransItemId, PrevTransValue = g.Sum(x => x.transferDetail.TransferQty) }
                               ) on itemCurrentBalance.ItemId equals transfer.ItemId into prevTransfer
                           from prevTrans in prevTransfer.DefaultIfEmpty()
                           select new ItemTransferOrderVm()
                           {
                               ItemId = item.BaseId,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               SectionName = item.Section.SectionName,
                               MainItemName = item.MainItem.MainItemName,
                               SubItemName = item.SubItem.SubItemName,
                               ItemCostPrice = itemCurrentBalance.CostPrice,
                               VendorName = item.Vendor.NameArab,
                               BuyMainPackageId = item.BuyMainPackage.BaseId,
                               BuyMainPackageName = item.BuyMainPackage.NameArab,
                               BuySubPackageName = item.BuySubPackage.NameArab,
                               BuyTradeTypeName = item.BuyTradeType.NameArab,
                               MedicineFormName = item.MedicineForm.NameArab,
                               ScientificGroupName = item.ScientificGroup.NameArab,
                               SellMainPackageName = item.SellMainPackage.NameArab,
                               SellSubPackageName = item.SellSubPackage.NameArab,
                               SellTradeTypeName = item.SellTradeType.NameArab,
                               Quantity = 0,
                               BonusQuantity = 0,
                               StockAccount = itemCurrentBalance.balance - (prevTrans == null ? 0 : Convert.ToInt32(prevTrans.PrevTransValue)),
                               IsDeficient = item.IsDeficient,
                               QuotaQuantity = item.QuotaQuantity,
                               IsAdmin = false,
                               NoVat = item.NoVat,
                               IsPromoted = item.IsPromoted,
                               OfferStartDate = item.OfferStartDate,
                               OfferEndDate = item.OfferEndDate,
                               OfferEndedDate = item.OfferEndedDate,
                               ConsumerPrice = itemCurrentBalance.ConsumerPrice
                           };

                //var FinalData = from D1 in data
                //                    //  join D2 in OnWayQty on D1.ItemId equals D2.ItemId into SubmittedData
                //                    //from FD in SubmittedData.DefaultIfEmpty()




                //var FinalData = from D1 in data
                //                from perTransfer in prevTransferOrders.Where(x => x.ItemId == D1.ItemId ).DefaultIfEmpty()
                //                select new ItemTransferOrderVm()
                //                {

                //                };

                //FinalData = FinalData.Where(x => ((x.IsPromoted == false) || (x.IsPromoted == true && x.OfferStartDate <= SoDocDate && x.OfferEndDate >= SoDocDate))
                //&& (x.StockAccount + x.QuantityOnWay > 0) && x.ConsumerPrice > 0 && x.ItemCostPrice > 0);
                return data;

            }
        }
        public bool UpdateRequestDetailsQuantities(int requestId, List<TransferOrderDetailsDto> updatedDetails)
        {
            try
            {
                // Get all existing detail requests for this request
                var existingDetailRequests = _requestService.GetAll()
                    .Where(r => r.RequestId == requestId && r.RequestDefId == 24)
                    .ToList();

                if (!existingDetailRequests.Any())
                    return false;

                // Track updated requests
                bool anyUpdated = false;

                foreach (var updatedDetail in updatedDetails)
                {
                    // Find the corresponding existing detail request
                    var existingDetailRequest = existingDetailRequests
                        .FirstOrDefault(r =>
                        {
                            var content = JsonConvert.DeserializeObject<dynamic>(r.RequestContent);
                            return content.ItemId == updatedDetail.ItemId;
                        });

                    if (existingDetailRequest != null)
                    {
                        // Deserialize the existing content
                        var content = JsonConvert.DeserializeObject<dynamic>(existingDetailRequest.RequestContent);

                        // Update the quantity
                        content.Quantity = updatedDetail.Quantity;

                        // Serialize back to JSON
                        var updatedContent = JsonConvert.SerializeObject(content);

                        // Update the request
                        existingDetailRequest.RequestContent = updatedContent;
                        _requestService.Update(existingDetailRequest);

                        anyUpdated = true;
                    }
                }

                return anyUpdated;
            }
            catch (Exception ex)
            {
                // Log the exception
                return false;
            }
        }





    }
}
