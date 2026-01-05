using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.Dtos;
using Newtonsoft.Json;
using PowerfulExtensions.Linq;

namespace Service.HubStore.Services
{
    public class StockOutHeaderService : BaseService<StockOutHeader>, IStockOutHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly IBranchService _branchService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly ITrafficLineService _trafficLineService;
        private readonly IDistrictService _districtService;
        private readonly IDistributionCycleService _distributionCycleService;
        private readonly IDayService _dayService;

        public StockOutHeaderService(IRepository<StockOutHeader> repository, IRequestService requestService, IClientService clientService, ITransactionTypeService transactionTypeService, IBranchService branchService, ISellOrderHeaderService sellOrderHeaderService, IShipmentTypeService shipmentTypeService, ITransferOrderHeaderService transferOrderHeaderService, ITrafficLineService trafficLineService, IDistrictService districtService, IDistributionCycleService distributionCycleService, IDayService dayService) : base(repository)
        {
            _dayService = dayService;
            _trafficLineService = trafficLineService;
            _distributionCycleService = distributionCycleService;
            _districtService = districtService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _shipmentTypeService = shipmentTypeService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _clientService = clientService;
            _transactionTypeService = transactionTypeService;
            _branchService = branchService;
            _repository = repository;
            _requestService = requestService;
        }


        public IQueryable<StockOutListIndex> GetStockOutRequestList(string userId)
        {
            var dataTable = _requestService.Request_GetRequestList(7, userId);
            var result = (from stockOut in dataTable.ToCollection<StockOutListIndex>().AsQueryable()
                          join client in _clientService.GetAll().AsQueryable() on stockOut.ClientId equals client.BaseId into result2
                          from res in result2.DefaultIfEmpty()
                          join branch in _branchService.GetAll().AsQueryable() on stockOut.BranchId equals branch.BaseId
                          join transactionType in _transactionTypeService.GetAll().AsQueryable() on stockOut.TransactionTypeId equals transactionType.BaseId
                          join sellOrder in _sellOrderHeaderService.GetAll().AsQueryable() on stockOut.SellOrderId equals sellOrder.BaseId into res3
                          from result3 in res3.DefaultIfEmpty()
                          join transferHeader in _transferOrderHeaderService.GetAll().AsQueryable() on stockOut.TransferOrderId equals transferHeader.BaseId into res4
                          from result4 in res4.DefaultIfEmpty()
                          select new StockOutListIndex
                          {
                              SellOrderReceiptId = result3 != null ? result3.ReceiptId : (int?)null,
                              BranchId = stockOut.BranchId,
                              BranchStockId = stockOut.BranchStockId,
                              DocDate = stockOut.DocDate,
                              EntryDate = stockOut.EntryDate,
                              IsDeleted = stockOut.IsDeleted,
                              LastStatus = stockOut.LastStatus,
                              LastStep = stockOut.LastStep,
                              Remarks = stockOut.Remarks,
                              RequestDefId = stockOut.RequestDefId,
                              RequestId = stockOut.RequestId,
                              Status = stockOut.Status,
                              StatusName = stockOut.StatusName,
                              Step = stockOut.Step,
                              StepName = stockOut.StepName,
                              ClientId = res == null ? null : stockOut.ClientId,
                              UserId = stockOut.UserId,
                              BranchName = branch.Name_Arab,
                              ClientName = res != null ? res.NameArab : "غير متوفر",
                              TransactionTypeId = stockOut.TransactionTypeId,
                              TransactionTypeName = transactionType.NameArab,
                              BranchStockName = stockOut.BranchStockName,
                              Notes = stockOut.Notes,
                              SellOrderId = stockOut.SellOrderId == null ? null : stockOut.SellOrderId,
                              ToBranch = stockOut.ToBranch,
                              InvoiceIssued = stockOut.InvoiceIssued,
                              TransferOrderId = stockOut.TransferOrderId,
                              IsSellOrder = res == null ? false : true,
                              TransferReceiptId = result4 == null ? (int?)null : result4.ReceiptId
                          }).AsQueryable();
            return result;
        }

        public StockOutHeaderVm GetRequestHeader(int id)
        {
            var header = (from so in _requestService.Request_GetRequest(id, 15).ToCollection<StockOutHeaderVm>().ToList()
                          join client in _clientService.GetAll().AsQueryable() on so.ClientId equals client.BaseId into res
                          from result in res.DefaultIfEmpty()
                          join branch in _branchService.GetAll().AsQueryable() on so.BranchId equals branch.BaseId
                          select new StockOutHeaderVm
                          {
                              BranchId = so.BranchId,
                              BranchStockId = so.BranchStockId,
                              DocDate = so.DocDate,
                              EntryDate = so.EntryDate,
                              IsDeleted = so.IsDeleted,
                              ClientId = so.ClientId,
                              BranchName = branch.Name_Arab,
                              ClientName = result == null ? null : result.NameArab,
                              TransactionTypeId = so.TransactionTypeId,
                              TransactionTypeName = so.TransactionTypeName,
                              Notes = so.Notes,
                              InvoiceIssued = so.InvoiceIssued,
                              SellOrderId = so.SellOrderId,
                              ToBranch = so.ToBranch,
                              TransferOrderId = so.TransferOrderId
                          }).FirstOrDefault();
            return header;
        }

        public IQueryable<StockOutHeaderDto> GetStockOutHeaderInDetail()
        {

            var data = _repository.GetAll().AsQueryable().Select(x => new StockOutHeaderDto()
            {
                BaseId = x.BaseId,
                ReceiptId = x.ReceiptId,
                ReceiptTypeId = x.ReceiptTypeId,
                ClientId = x.ToBranch,
                ClientName = _branchService.GetID(x.ToBranch??0).Name_Arab,
                Notes = x.Notes,
                SellOrderId = x.SellOrderId,
                SellOrderReceiptId = x.SellOrderHeader.ReceiptId,
                DocDate = x.DocDate,
                IsDeleted = x.IsDeleted,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                InvoiceIssued = x.InvoiceIssued,
                TotalAddedDiscount = x.TotalAddedDiscount,
                TotalPrice = x.TotalPrice,
                TotalDiscount = x.TotalDiscount,
                TotalValue = x.TotalValue,
                VatValue = x.VatValue,
                NetValue = x.NetValue,
                TransferOrderReceiptId = x.TransferOrderHeader.ReceiptId
            }).AsQueryable();
            return data;
        }

        public IQueryable<StockOutHeaderDto> GetStockOutHeaderById(int sellOrderId)
        {
            var data = from stockOut in _repository.GetAll().AsQueryable().Where(s => s.SellOrderId == sellOrderId)
                       join sellOrder in _sellOrderHeaderService.GetAll().AsQueryable() on stockOut.SellOrderId equals sellOrder.BaseId into res
                       from result in res.DefaultIfEmpty()
                       select new StockOutHeaderDto()
                       {
                           BaseId = stockOut.BaseId,
                           ClientId = stockOut.ClientId,
                           ClientName = stockOut.Client.NameArab,
                           Notes = stockOut.Notes,
                           SellOrderId = stockOut.SellOrderId,
                           DocDate = stockOut.DocDate,
                           IsDeleted = stockOut.IsDeleted,
                           BranchId = stockOut.BranchId,
                           BranchName = stockOut.Branch.Name_Arab,
                           InvoiceIssued = stockOut.InvoiceIssued,
                           TotalValue = stockOut.TotalValue,
                           TotalPrice = stockOut.TotalPrice,
                           NetValue = stockOut.NetValue,
                           TotalAddedDiscount = stockOut.TotalAddedDiscount,
                           TotalDiscount = stockOut.TotalDiscount,
                           VatValue = stockOut.VatValue,
                           ReceiptId = stockOut.ReceiptId,
                           SellOrderReceiptId = result == null ? 0 : result.ReceiptId

                       };
            return data;
        }
        public SuccessMessageDto UpdateReviewId(List<StockOutCompare> stockOutReviews)
        {
            var totalQuantity = stockOutReviews.Sum(x => x.Quantity);
            var reviewedQuantity = stockOutReviews.Sum(x => x.CompareQuantity);
            var successModel = new SuccessMessageDto();

            if (totalQuantity == reviewedQuantity)
            {
                var stockOutHeader = _repository.GetAll().AsQueryable().Where(x => x.BaseId == stockOutReviews.Select(c => c.StockOutHeaderId).FirstOrDefault()).FirstOrDefault();

                if (stockOutHeader != null)
                {
                    try
                    {
                        stockOutHeader.IsReviewed = true;
                        _repository.Update(stockOutHeader);
                        _repository.SaveChanges();
                        successModel.Success = true;
                    }

                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        successModel.Success = false;
                    }
                }

            }

            else
            {
                successModel.Success = false;
            }
            return successModel;
        }


        public List<StockOutHeaderVm> GetAllPendingHeaders()
        {
            var pendingStockOutsJson = _requestService.GetAll().AsQueryable().Where(x => x.RequestDefId == 15).Select(x => x.RequestContent);
            var pendingStockOuts = new List<StockOutHeaderVm>();

            foreach (var item in pendingStockOutsJson)
            {
                var stockOut = JsonConvert.DeserializeObject<StockOutHeaderVm>(item);
                pendingStockOuts.Add(stockOut);

            }

            var headers = (from so in pendingStockOuts
                           join client in _clientService.GetAll().ToList() on so.ClientId equals client.BaseId into res
                           from result in res.DefaultIfEmpty()
                           join branch in _branchService.GetAll().ToList() on so.BranchId equals branch.BaseId
                           select new StockOutHeaderVm
                           {
                               BranchId = so.BranchId,
                               BranchStockId = so.BranchStockId,
                               DocDate = so.DocDate,
                               EntryDate = so.EntryDate,
                               IsDeleted = so.IsDeleted,
                               ClientId = so.ClientId,
                               BranchName = branch.Name_Arab,
                               ClientName = result == null ? null : result.NameArab,
                               TransactionTypeId = so.TransactionTypeId,
                               TransactionTypeName = so.TransactionTypeName,
                               Notes = so.Notes,
                               InvoiceIssued = so.InvoiceIssued,
                               SellOrderId = so.SellOrderId,
                               ToBranch = so.ToBranch,
                               TransferOrderId = so.TransferOrderId
                           }).Distinct(x => x.SellOrderId).ToList();
            return headers;
        }


        public List<SellOrderVm> GetSellOrdersForStockOut()
        {

            var finalList = new List<SellOrderVm>();
            var data = (from sellorder in _sellOrderHeaderService.GetAll().AsEnumerable()
                        join shipment in _shipmentTypeService.GetAll().AsEnumerable() on sellorder.ShipmentTypeId equals shipment.BaseId
                        join client in _clientService.GetAll().AsEnumerable() on sellorder.ClientId equals client.BaseId
                        join branch in _branchService.GetAll().AsEnumerable() on sellorder.BranchId equals branch.BaseId
                        join PendingStockOut in GetAllPendingHeaders().AsEnumerable() on sellorder.BaseId equals PendingStockOut.SellOrderId into res2
                        from result2 in res2.DefaultIfEmpty()
                        join trafficLine in _trafficLineService.GetAll().AsEnumerable() on client.TrafficLineId equals trafficLine.BaseId into trafficResult
                        from trafficRes in trafficResult.DefaultIfEmpty()
                        join distributionCycle in _distributionCycleService.GetAll().AsEnumerable() on (trafficRes == null ? 0 : trafficRes.BaseId) equals distributionCycle.TrafficLineId into cycleResult
                        from cycleRes in cycleResult.DefaultIfEmpty()
                        join day in _dayService.GetAll().AsEnumerable() on (cycleRes == null ? 0 : cycleRes.DayId) equals day.BaseId into dayResult
                        from dayRes in dayResult.DefaultIfEmpty()
                        select new SellOrderVm
                        {
                            ReceiptId = sellorder.ReceiptId,
                            BaseId = sellorder.BaseId,
                            Reference = sellorder.Reference,
                            ClientName = client.NameArab,
                            ClientId = sellorder.ClientId,
                            DocDate = sellorder.DocDate,
                            DeliveryDate = sellorder.DeliveryDate,
                            BranchName = branch.Name_Arab,
                            ShipmentTypeName = shipment.NameArab,
                            EntryDate = sellorder.EntryDate,
                            TotalValue = sellorder.TotalValue,
                            BranchId = sellorder.BranchId,
                            BranchStockId = sellorder.BranchStockId,
                            StatusId = sellorder.StatusId,
                            HasStockOut = result2 == null ? false : true,
                            RemarksArab = sellorder.RemarksArab,
                            FromTime = cycleRes == null ? (TimeSpan?)null : cycleRes.FromTime.TimeOfDay,
                            ToTime = cycleRes == null ? (TimeSpan?)null : cycleRes.ToTime.TimeOfDay,
                            DistributionCycleId = cycleRes == null ? (int?)null : cycleRes.BaseId,
                            DayName = dayRes == null ? null : dayRes.NameEng
                        }).ToList();


            var filteredDataByday = data.Where(x => x.DayName == DateTime.Now.DayOfWeek.ToString()).OrderBy(x => x.FromTime).ToList();
            if (filteredDataByday.Count() > 0)
            {
                foreach (var item in filteredDataByday)
                {
                    if (DateTime.Now >= (DateTime.Now.Date + item.FromTime) && DateTime.Now <= (DateTime.Now.Date + item.ToTime))
                    {
                        finalList.Add(item);
                    }
                }

                var getFinalListIds = finalList.Select(x => x.BaseId).ToList();
                var notSelectedInFilterList = filteredDataByday.Where(x => !getFinalListIds.Contains(x.BaseId)).Distinct(x => x.BaseId).ToList();

                if (notSelectedInFilterList.Count > 0)
                {
                    foreach (var model in notSelectedInFilterList)
                    {
                        finalList.Add(model);
                    }
                }

                var finalListIds = finalList.Select(x => x.BaseId).ToList();
                var notInSameDayData = data.Where(x => x.DayName != DateTime.Now.DayOfWeek.ToString() && !finalListIds.Contains(x.BaseId)).OrderBy(x => x.FromTime).Distinct(x => x.BaseId).ToList();
                if (notInSameDayData.Count() > 0)
                {
                    foreach (var item2 in notInSameDayData)
                    {
                        finalList.Add(item2);
                    }
                }

                foreach (var item in data.Where(x => x.DistributionCycleId == null))
                {
                    finalList.Add(item);
                }
            }
            else
            {
                finalList = data.Distinct(x => x.BaseId).ToList();
            }
            return finalList;
        }
        public SuccessMessageDto CancelStockOut(int stockOutHeaderId, string userId)
        {
            var result = new SuccessMessageDto();
            try
            {
                var header = _repository.GetAll().AsQueryable()
                    .FirstOrDefault(x => x.BaseId == stockOutHeaderId);

                if (header == null)
                {
                    result.Success = false;
                    result.Message = "إذن الصرف غير موجود";
                    return result;
                }

               

                

                header.IsDeleted = true;

                _repository.Update(header);
                _repository.SaveChanges(); // استخدم SaveChanges من الـ Repository

                result.Success = true;
                result.Message = "تم إلغاء إذن الصرف بنجاح";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "حدث خطأ أثناء الإلغاء: " + ex.Message;
            }

            return result;
        }

    }
}
