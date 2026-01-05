using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Newtonsoft.Json;
using Service.HubStore.Helpers;
using PowerfulExtensions.Linq;

namespace Service.HubStore.Services
{
    public class StockOutDetailService : BaseService<StockOutDetail>, IStockOutDetailService
    {
        private readonly ISellOrderDetailsService _sellOrderDetailService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IRequestService _requestService;
        private readonly IRepository<StockOutDetail> _repository;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IBranchService _branchService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IMapper _mapper;
        private readonly ITransferOrderDetailService _transferOrderDetailService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IItemCostService _itemCostService;
        private readonly IItemPackageService _itemPackageService;
        public StockOutDetailService(
            ITransferOrderHeaderService transferOrderHeaderService,
            IBranchService branchService,
            IShipmentTypeService shipmentTypeService,
            ITransferOrderDetailService transferOrderDetailService,
            ISellOrderDetailsService sellOrderDetailService,
            ISellOrderHeaderService sellOrderHeaderService,
            IRepository<StockOutDetail> repository,
            IRequestService requestService,
            IItemService itemService,
            IPackageService packageService,
            IStockOutHeaderService stockOutHeaderService, IMapper mapper,
            IItemCurrentBalanceService itemCurrentBalanceService,
             IItemCostService itemCostService , IItemPackageService itemPackageService
            ) : base(repository)

        {
            _itemPackageService = itemPackageService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _itemCostService = itemCostService;
            _shipmentTypeService = shipmentTypeService;
            _branchService = branchService;
            _transferOrderDetailService = transferOrderDetailService;
            _sellOrderDetailService = sellOrderDetailService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _repository = repository;
            _requestService = requestService;
            _itemService = itemService;
            _packageService = packageService;
            _stockOutHeaderService = stockOutHeaderService;
            _mapper = mapper;
            _transferOrderHeaderService = transferOrderHeaderService;
        }

        public List<CoDetailIStockOut> GetCoDetailForEditStockOut(int sellOrderId, int requestId, string userId, int branchId)
        {
            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 19 && x.Status == 31 && x.UserId == userId && (x.RequestDefId == 15 || x.RequestDefId == 16) && x.RequestId != requestId).ToList();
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

            var models = from head in stockHeaders.Where(x => x.SellOrderId == sellOrderId)
                         join detail in stockDetails on head.BaseId equals detail.StockOutHeaderId
                         group new { head, detail } by new { detail.ItemId } into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.detail.Quantity),
                             BonusQuantity = g.Sum(x => x.detail.BonusQuantity.GetValueOrDefault())
                         };



            var requestDetails = _requestService.Request_GetRequest(requestId, 16).ToCollection<StockOutDetail>().AsEnumerable();

            var reqD = from rq in requestDetails
                       group new { rq } by new { rq.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.rq.Quantity),
                           BonusQuantity = g.Sum(r => r.rq.BonusQuantity)
                       };


            var sod = from ph in _sellOrderHeaderService.GetAll().AsQueryable()
                      join pd in _sellOrderDetailService.GetAll().AsQueryable() on ph.BaseId equals pd.SellOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //-------------->>> fuck area
                      join itemCost in _itemCostService.GetAll().AsQueryable().Where(x => x.BranchId == branchId) on pd.ItemId equals itemCost.ItemId
                      where ph.BaseId == sellOrderId
                      select new
                      {
                          ReceiptId = ph.ReceiptId,
                          SellOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //-------------->>> fuck area
                          PackageName = pack.NameArab, //-------------->>> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          MainDiscountValue = pd.MainDiscountValue,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          TotalPrice = pd.TotalPrice,
                          NoVat = itm.NoVat,
                          BranchId = ph.BranchId,
                          CostPrice = itemCost.CostValue
                      };




            var stOut = from stockInH in _stockOutHeaderService.GetAll().AsQueryable()
                        join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockOutHeaderId
                        where stockInH.SellOrderId == sellOrderId
                        group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.stockInD.Quantity),
                            BonusQuantity = g.Sum(x => x.stockInD.BonusQuantity)
                        };

            var balanceCount = CheckBalanceCount(sod.Select(x => new CurrentBalanceBalanceCountDto
            {
                ItemId = x.ItemId,
                BranchId = x.BranchId.GetValueOrDefault(),
            }).ToList());

            var dataForm = from soList in sod.AsEnumerable()
                           from balance in balanceCount.currentBalances.Where(x => x.BranchId == soList.BranchId && x.ItemId == soList.ItemId)
                           from stOutList in stOut.AsEnumerable().Where(st => st.ItemId == soList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == soList.ItemId).DefaultIfEmpty()
                           from r in reqD.AsEnumerable().Where(rD => rD.ItemId == soList.ItemId).DefaultIfEmpty()
                           where Convert.ToInt32(soList.Quantity)
                                 - (stOutList == null ? 0 : Convert.ToInt32(stOutList.Quantity))
                                 - (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity)) > 0
                           select new CoDetailIStockOut()
                           {
                               ReceiptId = soList.ReceiptId,
                               ItemId = soList.ItemId,
                               ItemName = soList.ItemName,
                               ItemNameEng = soList.ItemNameEng,
                               SellOrderId = sellOrderId,
                               ClientOrderQuantity = soList.Quantity,
                               BonusQuantity = soList.BounceQuantity.GetValueOrDefault(),
                               BonusReceived = (soList.BounceQuantity.GetValueOrDefault() -
                                                    (stOutList == null ? 0 : stOutList.BonusQuantity.GetValueOrDefault()) >= 0) ?
                                   soList.BounceQuantity.GetValueOrDefault() - (stOutList == null ? 0 : stOutList.BonusQuantity.GetValueOrDefault()) : 0,
                               PreviousQuantity = stOutList?.Quantity ?? 0,
                               BonusPreviousQuantity = stOutList?.BonusQuantity ?? 0,
                               ItemPackageId = soList.ItemPackageId, //-------------->>> fuck area
                               PackageName = soList.PackageName, //-------------->>> fuck area
                               ExpireDate = balance.BalanceCounter == 1 ? balance.ExpireDate : null,
                               BonusExpireDate = null,
                               BonusComment = null,
                               Quantity = soList.Quantity,
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               BonusPendingQuantity = prevReq == null ? 0 : prevReq.BonusQuantity,
                               Price = Math.Round(soList.NetValue.GetValueOrDefault() / soList.Quantity, 2),
                               ConsumerPrice = soList.Price,
                               CostPrice = soList.CostPrice,
                               MainDiscountValue = soList.MainDiscountValue.GetValueOrDefault(),
                               MainDiscountPercent = soList.MainDiscountPercent.GetValueOrDefault(),
                               AddedDiscountPercent = soList.AddedDiscountPercent.GetValueOrDefault(),
                               AddedDiscountValue = soList.AddedDiscountValue.GetValueOrDefault(),
                               NetValue = soList.NetValue.GetValueOrDefault(),
                               VatValue = soList.VatValue.GetValueOrDefault(),
                               TotalValue = soList.TotalValue,
                               TotalPrice = soList.TotalPrice,
                               StockOutQuantity = 0,
                               StockOutBonusQuantity = 0,
                               NoVat = soList.NoVat.GetValueOrDefault(),
                               BranchId = soList.BranchId,
                               BalanceCounter = balance.BalanceCounter,
                               AllBalancesOnlyOne = balanceCount.oneBalance,
                               BatchNumber = balance.BalanceCounter == 1 ? balance.BatchNumber : null
                           };




            return dataForm.ToList();

        }


        public (List<CurrentBalanceBalanceCountDto> currentBalances, bool oneBalance) CheckBalanceCount(List<CurrentBalanceBalanceCountDto> list)
        {
            var oneBalanceResponse = false;
            var data = (from current in _itemCurrentBalanceService.GetAll().AsEnumerable()
                        join sellOrder in list on new { current.ItemId, current.BranchId , current.ItemPackageId } equals new { sellOrder.ItemId, sellOrder.BranchId ,sellOrder.ItemPackageId }
                        group new { current, sellOrder } by new { current.ItemId, current.BranchId , current.ItemPackageId } into g
                        select new CurrentBalanceBalanceCountDto
                        {
                            ItemId = g.Key.ItemId,
                            BranchId = g.Key.BranchId,
                            BalanceCounter = g.Select(x => x.current.ItemId).Count(),
                            ItemPackageId = g.Key.ItemPackageId
                        }).ToList();

            var onlyOneBalance = (from d1 in data.Where(x => x.BalanceCounter == 1)
                                  from current in _itemCurrentBalanceService.GetAll().AsEnumerable().Where(x => x.ItemId == d1.ItemId && x.BranchId == d1.BranchId && x.ItemPackageId == d1.ItemPackageId)
                                  select new CurrentBalanceBalanceCountDto
                                  {
                                      ExpireDate = current.ExpireDate,
                                      BatchNumber = current.BatchNumber,
                                      BranchId = current.BranchId,
                                      ItemId = current.ItemId,
                                      ItemPackageId = current.ItemPackageId
                                  });

            var finalData = (from d1 in data
                             from d2 in onlyOneBalance.Where(x => x.ItemId == d1.ItemId && x.ItemPackageId == d1.ItemPackageId).DefaultIfEmpty()
                             select new CurrentBalanceBalanceCountDto
                             {
                                 ExpireDate = d2 == null ? null : d2.ExpireDate,
                                 BatchNumber = d2 == null ? null : d2.BatchNumber,
                                 BranchId = d1.BranchId,
                                 ItemId = d1.ItemId,
                                 BalanceCounter = d1.BalanceCounter,
                                 ItemPackageId = d1.ItemPackageId
                             }).ToList();

            var listItemsCount = list.Select(x => x.ItemId).Count();
            var oneBalanceItems = finalData.Where(x => x.BalanceCounter == 1).Count();

            if (listItemsCount == oneBalanceItems)
            {
                oneBalanceResponse = true;
            }
            return (finalData, oneBalanceResponse);
        }

        public List<CoDetailIStockOut> GetCoDetailForStockOut(int sellOrderId, string userId , int branchId)
        {

            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 19 && x.Status == 31 && x.UserId == userId && (x.RequestDefId == 15 || x.RequestDefId == 16)).ToList();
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

            var models = from head in stockHeaders.Where(x => x.SellOrderId == sellOrderId)
                         join detail in stockDetails on head.BaseId equals detail.StockOutHeaderId
                         group new { head, detail } by new { detail.ItemId , detail.ItemPackageId } into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.detail.Quantity),
                             BonusQuantity = g.Sum(x => x.detail.BonusQuantity.GetValueOrDefault()),
                             ItemPackageId = g.Key.ItemPackageId
                         };

            var sod = from sellOrderHeader in _sellOrderHeaderService.GetAll().AsQueryable()
                      join sellOrderDetail in _sellOrderDetailService.GetAll().AsQueryable() on sellOrderHeader.BaseId equals sellOrderDetail.SellOrderId
                      join itm in _itemService.GetAll().AsQueryable() on sellOrderDetail.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on sellOrderDetail.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId
                      from itemCost in _itemCostService.GetAll().AsQueryable().Where(x=>x.BranchId == branchId && x.ItemId == sellOrderDetail.ItemId /*&& x.ItemPackageId == itemPackage.BaseId*/)  //------------>>> cost area
                      where sellOrderHeader.BaseId == sellOrderId
                      select new
                      {
                          ReceiptId = sellOrderHeader.ReceiptId,
                          SellOrderId = sellOrderHeader.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = sellOrderDetail.Quantity,
                          BounceQuantity = sellOrderDetail.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //-------------->>> fuck area
                          PackageName = pack.NameArab, //-------------->>> fuck area
                          NetValue = sellOrderDetail.NetValue,
                          VatValue = sellOrderDetail.VatValue,
                          TotalValue = sellOrderDetail.TotalValue,
                          Price = sellOrderDetail.Price,
                          MainDiscountValue = sellOrderDetail.MainDiscountValue,
                          AddedDiscountValue = sellOrderDetail.AddedDiscountValue,
                          AddedDiscountPercent = sellOrderDetail.AddedDiscountPercent,
                          MainDiscountPercent = sellOrderDetail.MainDiscountPercent,
                          TotalPrice = sellOrderDetail.TotalPrice,
                          NoVat = itm.NoVat,
                          BranchId = sellOrderHeader.BranchId,
                          CostPrice = itemCost.CostValue
                      };




            var stOut = from stockInH in _stockOutHeaderService.GetAll().AsQueryable()
                        join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockOutHeaderId
                        where stockInH.SellOrderId == sellOrderId
                        group new { stockInH, stockInD } by new { stockInD.ItemId , stockInD.ItemPackageId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.stockInD.Quantity),
                            BonusQuantity = g.Sum(x => x.stockInD.BonusQuantity),
                            ItemPackageId = g.Key.ItemPackageId
                        };


            //var OneBalanceList = from current in _itemCurrentBalanceService.GetAll().AsEnumerable() group new { current } by new { ItemId = current.ItemId, BranchId = current.BranchId }


            var balanceCount = CheckBalanceCount(sod.Select(x => new CurrentBalanceBalanceCountDto
            {
                ItemId = x.ItemId,
                BranchId = x.BranchId.GetValueOrDefault(),
                ItemPackageId = x.ItemPackageId

            }).ToList());

            var dataForm = from soList in sod.AsEnumerable()
                           from balance in balanceCount.currentBalances.Where(x => x.BranchId == soList.BranchId && x.ItemId == soList.ItemId && x.ItemPackageId == soList.ItemPackageId)
                           from stOutList in stOut.AsEnumerable().Where(st => st.ItemId == soList.ItemId && st.ItemPackageId == soList.ItemPackageId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == soList.ItemId && pr.ItemPackageId == soList.ItemPackageId).DefaultIfEmpty() //---------------->>> fuck area
                           where Convert.ToInt32(soList.Quantity)
                                 - (stOutList == null ? 0 : Convert.ToInt32(stOutList.Quantity))
                                 - (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity)) > 0
                           select new CoDetailIStockOut()
                           {
                               ReceiptId = soList.ReceiptId,
                               ItemId = soList.ItemId,
                               ItemName = soList.ItemName,
                               ItemNameEng = soList.ItemNameEng,
                               SellOrderId = sellOrderId,
                               ClientOrderQuantity = soList.Quantity,
                               BonusQuantity = soList.BounceQuantity.GetValueOrDefault(),
                               BonusReceived = (soList.BounceQuantity.GetValueOrDefault() -
                                                    (stOutList == null ? 0 : stOutList.BonusQuantity.GetValueOrDefault()) >= 0) ?
                                   soList.BounceQuantity.GetValueOrDefault() - (stOutList == null ? 0 : stOutList.BonusQuantity.GetValueOrDefault()) : 0,
                               PreviousQuantity = stOutList?.Quantity ?? 0,
                               BonusPreviousQuantity = stOutList?.BonusQuantity ?? 0,
                               ItemPackageId = soList.ItemPackageId, //-------------->>> fuck area
                               PackageName = soList.PackageName, //-------------->>> fuck area
                               ExpireDate = balance.BalanceCounter == 1 ? balance.ExpireDate : null,
                               BonusExpireDate = null,
                               BonusComment = null,
                               Quantity = soList.Quantity,
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               BonusPendingQuantity = prevReq == null ? 0 : prevReq.BonusQuantity,
                               Price = Math.Round(soList.NetValue.GetValueOrDefault() / soList.Quantity, 2),
                               ConsumerPrice = soList.Price,
                               CostPrice = soList.CostPrice,
                               MainDiscountValue = soList.MainDiscountValue.GetValueOrDefault(),
                               MainDiscountPercent = soList.MainDiscountPercent.GetValueOrDefault(),
                               AddedDiscountPercent = soList.AddedDiscountPercent.GetValueOrDefault(),
                               AddedDiscountValue = soList.AddedDiscountValue.GetValueOrDefault(),
                               NetValue = soList.NetValue.GetValueOrDefault(),
                               VatValue = soList.VatValue.GetValueOrDefault(),
                               TotalValue = soList.TotalValue,
                               TotalPrice = soList.TotalPrice,
                               StockOutQuantity = 0,
                               StockOutBonusQuantity = 0,
                               NoVat = soList.NoVat.GetValueOrDefault(),
                               BranchId = soList.BranchId,
                               BalanceCounter = balance.BalanceCounter,
                               AllBalancesOnlyOne = balanceCount.oneBalance,
                               BatchNumber = balance.BalanceCounter == 1 ? balance.BatchNumber : null
                           };

            return dataForm.ToList();
        }

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public List<StockOutDetailForStockOutReturnVm> GetStockDetailsForStockOutReturn(int headerId)
        //{

        //    var req = _requestService.GetAll().AsQueryable().Where(x => x.RequestContent.Contains("\"ItemId\":80420") && x.Step == 21 && x.Status == 35 && (x.RequestDefId == 13 || x.RequestDefId == 14)).ToList();
        //    var returnHeaders = new List<StockOutReturnHeader>();
        //    var returnDetails = new List<StockOutReturnDetail>();
        //    foreach (var item in req)
        //    {
        //        if (item.RequestDefId == 13)
        //        {
        //            var returnHeader = JsonConvert.DeserializeObject<StockOutReturnHeader>(item.RequestContent);
        //            returnHeader.BaseId = item.RequestId;
        //            returnHeaders.Add(returnHeader);
        //        }
        //        if (item.RequestDefId == 14)
        //        {
        //            var returnDetail = JsonConvert.DeserializeObject<StockOutReturnDetail>(item.RequestContent);
        //            returnDetail.StockOutReturnHeaderId = item.RequestId;
        //            returnDetails.Add(returnDetail);
        //        }
        //    }

        //    var models = from head in returnHeaders.Where(x => x.OrderId == headerId)
        //                 from detail in returnDetails.Where(x => x.StockOutReturnHeaderId == head.BaseId)
        //                 select new
        //                 {
        //                     OrderId = head.OrderId,
        //                     ItemId = detail.ItemId,
        //                     Quantity = detail.Quantity
        //                 };




        //    var Details = _repository.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == headerId).ToList();

        //    var DetailsList = new List<StockOutDetailForStockOutReturnVm>();
        //    foreach (var Detail in Details)
        //    {
        //        var model = new StockOutDetailForStockOutReturnVm();

        //        model.BonusExpireDate = Detail.BonusExpireDate;
        //        model.BonusQuantity = Detail.BonusQuantity.GetValueOrDefault();
        //        model.ExpireDate = Detail.ExpireDate;
        //        model.ItemName = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == Detail.ItemId).Select(x => x.NameArab).FirstOrDefault();
        //        model.ItemNameEng = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == Detail.ItemId).Select(x => x.NameEng).FirstOrDefault();
        //        //model.PackageName = _packageService.GetAll().AsQueryable().Where(x => x.BaseId == Detail.PackageId).Select(x => x.NameArab).FirstOrDefault(); //------->>> fuck area
        //        model.Price = Detail.Price;
        //        model.Quantity = Detail.Quantity;
        //        model.RemarksArab = Detail.RemarksArab;
        //        model.ItemId = Detail.ItemId;
        //        model.BatchNumber = Detail.BatchNumber;
        //        DetailsList.Add(model);


        //    }



        //    return DetailsList;
        //}



        public List<StockOutDetailVm> GetStockOutRequestDetails(int id)
        {
            var header = _stockOutHeaderService.GetRequestHeader(id);
            var Sellorder = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == header.SellOrderId).FirstOrDefault();
            var TransferOrder = _transferOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == header.TransferOrderId).FirstOrDefault();
            var details = _requestService.Request_GetRequest(id, 16).ToCollection<StockOutDetailNewVm>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (
                from stockOut in details
                from item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId) && x.BaseId == stockOut.ItemId)
                from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x => x.BaseId == stockOut.PackageId).DefaultIfEmpty()
                from package in _packageService.GetAll().AsQueryable().Where(x => x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                join transferOrder in _transferOrderDetailService.GetAll().AsQueryable() on new { header.TransferOrderId, stockOut.ItemId } equals new { transferOrder.TransferOrderId, transferOrder.ItemId } into transResult
                           from trans in transResult.DefaultIfEmpty()
                           select new StockOutDetailVm
                           {
                               ReceiptId = header.TransactionTypeId == 6 ? (Sellorder == null ? (int?)null : Sellorder.ReceiptId) : (TransferOrder == null ? (int?)null : TransferOrder.ReceiptId),
                               ItemId = stockOut.ItemId,
                               ItemPackageId = stockOut.PackageId,
                               ExpireDate = stockOut.ExpireDate,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab,
                               SellOrderId = header.SellOrderId,
                               BonusQuantity = stockOut.BonusQuantity,
                               BatchNumber = stockOut.BatchNumber,
                               Price = stockOut.Price,
                               SellOrderQuantity = stockOut.SellOrderQuantity,
                               BonusReceived = stockOut.BonusReceived,
                               Quantity = trans == null ? stockOut.Quantity : (int)trans.Quantity,
                               ReturnQuantity = stockOut.ReturnQuantity,
                               PreviousQuantity = stockOut.PreviousQuantity,
                               ConsumerPrice = stockOut.ConsumerPrice,
                               TotalPrice = stockOut.TotalPrice,
                               TotalValue = stockOut.TotalValue,
                               NetValue = stockOut.NetValue,
                               AddedDiscountValue = stockOut.AddedDiscountValue,
                               AddedDiscountPercent = stockOut.AddedDiscountPercent,
                               MainDiscountPercent = stockOut.MainDiscountPercent,
                               MainDiscountValue = stockOut.MainDiscountValue,
                               Serial = trans == null ? 0 : trans.Serial,
                               VatValue = stockOut.VatValue,
                               RemarksArab = stockOut.RemarksArab,
                               Notes = stockOut.Notes,
                               BonusExpireDate = stockOut.BonusExpireDate,
                               CostPrice = stockOut.CostPrice,
                               TransferOrderId = header.TransferOrderId,
                               OutQuantity = stockOut.Quantity,
                               InQuantity = stockOut.InQuantity
                           }).ToList();
            return Details;
        }

        public List<TransferOrderDetailsDto> GetStockOutTotalsByTransferId(int transferId)
        {
            var data = (from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.TransferOrderId == transferId)
                       from stockOutDetail in _repository.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutHeader.BaseId)
                       group new { stockOutHeader, stockOutDetail } by new { stockOutDetail.ItemId }
                       into g
                       select new TransferOrderDetailsDto
                       {
                           ItemId = g.Key.ItemId,
                           TotalValue = g.Sum(x => x.stockOutDetail.TotalValue)
                       }).ToList();
            return data;

        }

      
    }
}
