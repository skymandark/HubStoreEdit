using System;
using System.Collections.Generic;
using System.Linq;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;

namespace HubStore.Controllers
{
    [Authorize]
    public class StockOutRequestController : Controller
    {
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IBranchService _branchService;
        private readonly IBranchStockService _branchStockService;
        private readonly IClientService _clientService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IRequestService _requestService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly IPackageService _packageService;
        private readonly IItemService _itemService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly ITransferOrderDetailService _transferOrderDetailService;
        private readonly ILogService _logService;
        private readonly IItemPackageService _itemPackageService;

        public StockOutRequestController(IStockOutHeaderService stockOutHeaderService, IBranchService branchService, IBranchStockService branchStock, IClientService clientService, ISellOrderHeaderService sellOrderHeaderService, IStockOutDetailService stockOutDetailService, IRequestService requestService, IItemCurrentBalanceService itemCurrentBalanceService, ITransactionTypeService transactionTypeService, IPackageService packageService, IItemService itemService, ITransferOrderHeaderService transferOrderHeaderService, ITransferOrderDetailService transferOrderDetailService, ILogService logService , IItemPackageService itemPackageService)
        {
            _itemPackageService = itemPackageService;
            _transferOrderDetailService = transferOrderDetailService;
            _logService = logService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _stockOutHeaderService = stockOutHeaderService;
            _branchService = branchService;
            _branchStockService = branchStock;
            _clientService = clientService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _requestService = requestService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _transactionTypeService = transactionTypeService;
            _packageService = packageService;
            _itemService = itemService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_stockOutHeaderService.GetStockOutRequestList(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }


        public IActionResult ReadTransferOrders(DataSourceLoadOptions loadOptions, int FromBranchId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_transferOrderHeaderService.GetUnSpentOrders(FromBranchId).Where(x => x.TransferOrderStatusId == 0).OrderByDescending(x => x.BaseId).ToList(), loadOptions);
            return Json(data);
        }

        public IActionResult ReadTransferOrdersDetails(DataSourceLoadOptions loadOptions, int id, int RequestId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            if (RequestId == 0)
            {
                var data = DataSourceLoader.Load(_transferOrderDetailService.GetTransferOrderDetails(id, UserId).OrderByDescending(x => x.BaseId).ToList(), loadOptions);
                return Json(data);
            }
            else
            {
                var data = DataSourceLoader.Load(_transferOrderDetailService.GetTransferOrderDetailsForEdit(id, UserId, RequestId).OrderByDescending(x => x.BaseId).ToList(), loadOptions);
                return Json(data);
            }

        }


        public IActionResult SellOrderStatus(DataSourceLoadOptions loadOptions, int id, int status)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var SellOrder = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == id).FirstOrDefault();
            SellOrder.OrdersStatusDefId = status;


            try
            {
                _sellOrderHeaderService.Update(SellOrder);

                if (status == 1)
                    return Json(new { message = "امر الصرف الآن قيد المراجعة" });

                else
                    return Json(new { message = "امر الصرف الآن جاهز للصرف " });
            }
            catch (Exception e)
            {
                return Json(new { message = "حدث خطأ" });
            }
        }

        public IActionResult Save(int RequestId, int SoId, bool IsSellOrder, bool IsTransferApprove)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            var model = new StockOutVm();

            model.RequestId = RequestId;
            model.DocDate = DateTime.Today;
            if (RequestId == 0 && SoId == 0)
            {
                model.ToBranch = 0;
                model.BranchList = _branchService.GetAll().ToList();
                model.TransactionTypeList = _transactionTypeService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == 6 || x.BaseId == 11).ToList();
                model.DirectSaveflag = false;
                model.IsSellOrder = true;
                return View(model);
            }
            else if (RequestId > 0 && SoId == 0)
            {
                var header = _stockOutHeaderService.GetRequestHeader(RequestId);
                var detail = _stockOutDetailService.GetStockOutRequestDetails(RequestId);
                model.DirectSaveflag = false;
                model.ClientId = header.ClientId;
                model.ClientName = header.ClientName;
                model.Notes = header.Notes;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate;
                model.StockOutDetail = detail;
                model.transferOrderDetails = detail.Select(x => new TransferOrderDetailsDto
                {
                    InQuantity = x.InQuantity.GetValueOrDefault(),
                    Serial = x.Serial,
                    ItemCostPrice = x.CostPrice,
                    ItemId = x.ItemId,
                    ItemName = x.ItemName,
                    ItemNameEng = x.ItemNameEng,
                    OutQuantity = x.OutQuantity.GetValueOrDefault(),
                    Price = 0,
                    Quantity = x.Quantity,
                    TransferOrderId = x.TransferOrderId.GetValueOrDefault(),
                    TransferReceiptId = x.ReceiptId,
                    BatchNumber = x.BatchNumber,
                    ExpireDate = x.ExpireDate,
                    ConsumerPrice = x.ConsumerPrice,
                    MainDiscountPercent =x.MainDiscountPercent,
                    MainDiscountValue = x.MainDiscountValue,
                    TotalValue = x.TotalValue,
                    TotalPrice = x.TotalPrice,
                    NetValue = x.NetValue
                }).ToList();
                model.BranchId = header.BranchId;
                model.BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId).Select(s => s.Name_Arab).FirstOrDefault();
                model.BranchStockId = header.BranchStockId;
                model.TransactionTypeId = header.TransactionTypeId;
                model.TransactionTypeName = _transactionTypeService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == header.TransactionTypeId).Select(s => s.NameArab).FirstOrDefault();
                model.SellOrderId = header.SellOrderId;
                model.IsSellOrder = IsSellOrder;
                model.TransferOrderId = header.TransferOrderId;
                model.IsTransferApprove = IsTransferApprove;
                model.BranchList = _branchService.GetAll().ToList();
                model.ToBranch = header.ToBranch == null ? 0 : header.ToBranch;
                model.RequestId = RequestId;
                return View(model);
            }

            else
            {
                var SellOrderData = (from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == SoId)
                                     join client in _clientService.GetAll().AsQueryable() on sellOrder.ClientId equals client.BaseId
                                     join branch in _branchService.GetAll().AsQueryable() on sellOrder.BranchId equals branch.BaseId into result
                                     from res in result.DefaultIfEmpty()
                                     select new StockOutVm
                                     {
                                         EntryDate = DateTime.Now,
                                         DocDate = DateTime.Now,
                                         ReceiptId = sellOrder.ReceiptId,
                                         SellOrderId = sellOrder.BaseId,
                                         ClientId = sellOrder.ClientId,
                                         ClientName = client.NameArab,
                                         BranchId = sellOrder.BranchId.GetValueOrDefault(),
                                         BranchName = res.Name_Arab,
                                         Notes = sellOrder.Notes,
                                         TransactionTypeId = 6,
                                         TransactionTypeName = "امر بيع",
                                         ToBranch = 0

                                     }).FirstOrDefault();
                SellOrderData.DirectSaveflag = true;
                SellOrderData.IsSellOrder = true;
                return View(SellOrderData);

            }
        }


        [HttpPost]
        public IActionResult Save(StockOutVm stocksOutVm)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();

            var header = new StockOutHeaderTypeNew()
            {
                ClientId = stocksOutVm.ClientId,
                EntryDate = DateTime.Now,
                DocDate = stocksOutVm.DocDate,
                IsDeleted = false,
                Notes = stocksOutVm.Notes,
                Hide = false,
                DocHeaderId = 0,
                BranchId = stocksOutVm.BranchId,
                ActionDate = DateTime.Now,
                ActionType = stocksOutVm.RequestId == 0 ? "I" : "U",
                BranchStockId = stocksOutVm.BranchStockId,
                InvoiceIssued = false,
                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";"),
                TransactionTypeId = stocksOutVm.TransactionTypeId,
                ToBranch = stocksOutVm.ToBranch,
                SellOrderId = stocksOutVm.TransactionTypeId == 11 ? (int?)null : stocksOutVm.SellOrderId,
                TotalValue = stocksOutVm.TotalValue,
                TotalAddedDiscount = stocksOutVm.TotalAddedDiscount,
                TotalDiscount = stocksOutVm.TotalDiscount,
                TotalPrice = stocksOutVm.TotalPrice,
                VatValue = stocksOutVm.VatValue,
                NetValue = stocksOutVm.NetValue,
                IsRevised = true,
                TransferOrderId = stocksOutVm.TransactionTypeId == 6 ? (int?)null : stocksOutVm.TransferOrderId,
                IsReviewed = false
            };



            var detailList = new List<StockOutDetailTypeNew>();
            var serial = 1;

            if (stocksOutVm.TransactionTypeId == 6)
            {
                foreach (var item in stocksOutVm.StockOutDetail)
                {
                    var model = new StockOutDetailTypeNew();

                    model.ConsumerPrice = item.ConsumerPrice;
                    model.BatchNumber = item.BatchNumber;
                    model.Serial = serial;
                    model.ItemId = item.ItemId;
                    model.PackageId = item.ItemPackageId;
                    model.Quantity = item.Quantity;
                    model.BonusQuantity = item.BonusQuantity;
                    model.Price = 0;
                    model.ExpireDate = item.ExpireDate;
                    model.BonusExpireDate = item.ExpireDate;
                    model.ActionDate = DateTime.Now;
                    model.DocHeaderId = null;
                    model.Hide = false;
                    model.Notes = "";
                    model.RemarksArab = "";
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.TotalValue = item.TotalValue;
                    model.MainDiscountPercent = item.MainDiscountPercent;
                    model.MainDiscountValue = item.MainDiscountValue;
                    model.AddedDiscountPercent = item.AddedDiscountPercent;
                    model.AddedDiscountValue = item.AddedDiscountValue;
                    model.TotalPrice = item.TotalPrice;
                    model.VatValue = item.VatValue;
                    model.NetValue = item.NetValue;
                    model.CostPrice = item.CostPrice;
                    model.ActionType = stocksOutVm.RequestId == 0 ? "I" : "U";
                    model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                    serial++;
                    detailList.Add(model);
                }
            }

            else
            {
                foreach (var item in stocksOutVm.transferOrderDetails)
                {
                    var model = new StockOutDetailTypeNew();
                    model.PackageId = _itemService.GetID(item.ItemId).BuyMainPackageId;
                    model.ConsumerPrice = item.ConsumerPrice;
                    model.BatchNumber = item.BatchNumber;
                    model.Serial = serial;
                    model.ItemId = item.ItemId;
                    model.BonusQuantity = item.BonusQuantity;
                    model.Quantity = (int)item.OutQuantity;
                    model.Price = 0;
                    model.ExpireDate = item.ExpireDate;
                    model.BonusExpireDate = item.ExpireDate;
                    model.ActionDate = DateTime.Now;
                    model.DocHeaderId = null;
                    model.Hide = false;
                    model.Notes = "";
                    model.RemarksArab = "";
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.CostPrice = item.ItemCostPrice;
                    model.ActionType = stocksOutVm.RequestId == 0 ? "I" : "U";
                    model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                    model.TotalValue = item.TotalValue;
                    model.TotalPrice = item.TotalPrice;
                    model.NetValue = item.NetValue;
                    model.MainDiscountPercent = item.MainDiscountPercent;
                    model.MainDiscountValue = item.MainDiscountValue;
                    model.VatValue = item.VatValue;
                    serial++;
                    detailList.Add(model);
                }


            }
            if (stocksOutVm.RequestId == 0)
            {
                result = _requestService.Request_AddRequestStockOut(7, null, userName, userId, iPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;

                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.StockOutHeadersRequest, null, SerializeObject(header), requestId);
                _logService.AddLog(LogData.StockOutDetailsRequest, null, SerializeObject(detailList), requestId);

            }
            else
            {
                result = _requestService.Request_AddRequestStockOut(7, stocksOutVm.RequestId, userName, userId, iPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == stocksOutVm.RequestId && x.RequestDefId == RequestData.StockOutHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == stocksOutVm.RequestId && x.RequestDefId == RequestData.StockOutDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.StockOutHeadersRequest, oldHeader, SerializeObject(header), stocksOutVm.RequestId);
                _logService.AddLog(LogData.StockOutDetailsRequest, oldDetail, SerializeObject(detailList), stocksOutVm.RequestId);
            }
            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }

        public IActionResult ReadCo(DataSourceLoadOptions loadOptions, int clientId, int BranchId)
        {
            var myData = _stockOutHeaderService.GetSellOrdersForStockOut().Where(x => x.ClientId == clientId && x.StatusId == 1 && x.BranchId == BranchId).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }


        public IActionResult ReadAllSellOrders(DataSourceLoadOptions loadOptions)
        {
            var myData = _stockOutHeaderService.GetSellOrdersForStockOut().AsQueryable().Where(x => x.StatusId == 1);
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        //public IActionResult DirectSave(int id)
        //{



        public IActionResult ReadCoDetail(DataSourceLoadOptions loadOptions, int sellOrderId, int RequestId ,int branchId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (RequestId == 0)
            {
                var myData = _stockOutDetailService.GetCoDetailForStockOut(sellOrderId, userId , branchId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
            else
            {
                var myData = _stockOutDetailService.GetCoDetailForEditStockOut(sellOrderId, RequestId, userId , branchId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
        }

        public int GetpendingQuantity(int PendingQuantity)
        {

            return PendingQuantity;

        }

        public int GetQuantity(int Quantity)
        {

            return Quantity;

        }

        public IActionResult GetItemOpenBalanceIndex(DataSourceLoadOptions loadOptions, int ItemPackageId, int itemId, int requestId, int Quantity, int BranchId)
        {
            if (requestId == 0)
            {
                var IndexData = _itemCurrentBalanceService.GetItemOpenBalanceForStockOut(itemId, requestId, BranchId , ItemPackageId).AsQueryable();
                var Data = DataSourceLoader.Load(IndexData, loadOptions);
                return Json(Data);
            }
            else
            {
                var requestDetails = _requestService.Request_GetRequest(requestId, 16).ToCollection<StockOutDetailVm>().ToList();
                var indexData = _itemCurrentBalanceService.GetItemOpenBalanceForStockOut(itemId, requestId, BranchId , ItemPackageId).AsQueryable().ToList();

                var itemInList = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == itemId).ToList();

                var dataJoin = from data in indexData
                               join request in requestDetails on new { data.ItemId, data.ExpireDate, data.BatchNumber } equals new { request.ItemId, request.ExpireDate, request.BatchNumber } into myRequest
                               from request in myRequest.DefaultIfEmpty()
                               join branch in _branchService.GetAll().AsQueryable() on data.BranchId equals branch.BaseId
                               join itemPackage in _itemPackageService.GetAll().AsQueryable() on data.ItemPackageId equals itemPackage.BaseId
                               join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                               join item in itemInList on data.ItemId equals item.BaseId
                               select new ItemOpenBalanceForStockOutVm
                               {

                                   BaseId = data.BaseId,
                                   ItemId = data.ItemId,
                                   BalanceQuantity = data.BalanceQuantity,
                                   BonusQuantity = request == null ? 0 : request.BonusQuantity.GetValueOrDefault(),
                                   ConsumerPrice = data.ConsumerPrice,
                                   ItemPackageId = data.ItemPackageId,
                                   SellOrderQuantity = request == null ? data.SellOrderQuantity.GetValueOrDefault() : Quantity - request.Quantity,
                                   BranchId = data.BranchId,
                                   BranchName = branch.Name_Arab,
                                   CostPrice = data.CostPrice,
                                   ExpireDate = data.ExpireDate,
                                   StockDate = data.StockDate,
                                   PackageName = package.NameArab,
                                   OpenQuantity = data.OpenQuantity,
                                   ItemName = item.NameArab,
                                   ItemNameEng = item.NameEng,
                                   BatchNumber = data.BatchNumber,
                                   NoVat = branch.BranchClassificationId == 2 ? true : item.NoVat

                               };

                var Data = DataSourceLoader.Load(dataJoin, loadOptions);
                return Json(Data);
            }

        }

        public JsonResult GetClientName(string term)
        {
            var clientList = _clientService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                ClientName = x.NameArab,
                ClientId = x.BaseId
            }).Take(20).ToList();
            return Json(clientList);
        }
        public JsonResult GetClientId(int term)
        {
            var clientList = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                SupplierName = x.NameArab,
                SupplierId = x.BaseId
            }).Take(20).ToList();
            return Json(clientList);
        }

        public IActionResult GetToBranches(int id)
        {
            var branches = _branchService.GetAll().AsQueryable().Where(x => x.BaseId != 0 && x.BaseId != id).ToList();
            return Json(new { data = branches.Select(x => new { BaseId = x.BaseId, NameArab = x.Name_Arab }) });

        }

    }
}