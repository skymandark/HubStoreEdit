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
    public class StockOutReturnRequestController : Controller
    {
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly IBranchService _branchService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ILogService _logService;

        public StockOutReturnRequestController(IStockOutReturnHeaderService stockOutReturnHeaderService, IRequestService requestService, IClientService clientService, ITransactionTypeService transactionTypeService, IBranchService branchService, ISellOrderHeaderService sellOrderHeaderService, IStockOutReturnDetailService stockOutReturnDetailService, IStockOutDetailService stockOutDetailService, IStockOutHeaderService stockOutHeaderService, IItemService itemService, IPackageService packageService,ILogService logService)
        {
            _stockOutHeaderService = stockOutHeaderService;
            _itemService = itemService;
            _packageService = packageService;
            _logService = logService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _requestService = requestService;
            _clientService = clientService;
            _transactionTypeService = transactionTypeService;
            _branchService = branchService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
            _stockOutDetailService = stockOutDetailService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_stockOutReturnHeaderService.GetStockOutReturnRequestList(userId).OrderByDescending(x => x.RequestId), loadOptions);
            return Json(data);
        }

        public IActionResult ReadCo(DataSourceLoadOptions loadOptions, int clientId, int BranchId)
        {
            var myData = _sellOrderHeaderService.GetSellOrders().Where(x => x.ClientId == clientId && x.BranchId == BranchId).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult ReadSo(DataSourceLoadOptions loadOptions, int clientId, int sellOrderId)
        {
            var DetailedList = _stockOutReturnDetailService.GetStockOutForNewStockOutReturn(clientId, sellOrderId);
            return Json(DetailedList);
        }

        public IActionResult ReadSoDetail(DataSourceLoadOptions loadOptions, int sellOrderId, int RequestId, int transactionTypeId)
        {
            var userId = HttpContext.Session.GetString("UserId");


            if (transactionTypeId == 6)  // أمر بيع
            {
                if (RequestId == 0)
                {
                    var myData = _stockOutReturnDetailService.GetSoDetailForReturn(sellOrderId, userId);
                    var data = DataSourceLoader.Load(myData, loadOptions);
                    return Json(data);

                }
                else
                {
                    var myData = _stockOutReturnDetailService.GetSoDetailForEditReturn(sellOrderId, RequestId, userId);
                    var data = DataSourceLoader.Load(myData, loadOptions);
                    return Json(data);

                }
            }
            else  // transactionTypeId == 9  أمر ارتجاع
            {
                if (RequestId == 0)
                {
                    var myData = _stockOutReturnDetailService.GetSoDetailForReturn(sellOrderId, userId);
                    var data = DataSourceLoader.Load(myData, loadOptions);
                    return Json(data);

                }
                else
                {
                    var myData = _stockOutReturnDetailService.GetSoDetailForEditReturn(sellOrderId, RequestId, userId);
                    var data = DataSourceLoader.Load(myData, loadOptions);
                    return Json(data);

                }
            }
        }

        public IActionResult Save(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var model = new StockOutReturnVm();

            model.RequestId = id;
            model.TransactionTypeList = _transactionTypeService.GetAll().AsQueryable().Where(x => x.BaseId == 6 || x.BaseId == 9).ToList();
            //model.BranchList = _branchService.GetAll().AsQueryable().Where(x => x.BranchClassificationId != 2).ToList();
            model.BranchList = _branchService.GetAll().AsQueryable().ToList();
            model.TransactionTypeId = 9;
            if (id == 0)
            {
                model.DocDate = DateTime.Today;
                model.BranchStockId = 0;
                return View(model);
            }
            else
            {

                var header = _stockOutReturnHeaderService.GetRequestHeader(id);
                var detail = _stockOutReturnDetailService.GetStockOutReturnRequestDetails(id);

                model.ClientId = header.ClientId;
                model.ClientName = header.ClientName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate;
                model.Remarks = header.Remarks;
                model.Reference = header.Reference;
                model.StockOutReturnDetailList = detail;
                model.OrderId = header.OrderId;
                model.BranchId = header.BranchId;
                model.BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId).Select(s => s.Name_Arab).FirstOrDefault();
                model.BranchStockId = header.BranchStockId;
                model.TotalValue = header.TotalValue;
                model.TransactionTypeId = header.TransactionTypeId;
                model.TransactionTypeName = _transactionTypeService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == header.TransactionTypeId).Select(s => s.NameArab).FirstOrDefault();

                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Save(StockOutReturnVm model)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();

            var header = new StockOutReturnHeaderTypeVm()
            {
                BranchId = model.BranchId,
                Reference = model.Reference,
                Remarks = model.Remarks,
                Notes = "",
                TotalValue = model.TotalValue,
                BranchStockId = 1,
                DocDate = model.DocDate,
                IsDeleted = false,
                EntryDate = DateTime.Now,
                DocHeaderId = null,
                ActionDate = DateTime.Now,
                Hide = false,
                ActionType = model.RequestId == 0 ? "I" : "U",
                UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";"),
                OrderId = model.OrderId,
                ClientId = model.ClientId,
                TransactionTypeId = model.TransactionTypeId,
                NetValue = model.NetValue,
                TotalAddedDiscount = model.TotalAddedDiscount,
                TotalDiscount = model.TotalDiscount,
                TotalPrice = model.TotalPrice,
                VatValue = model.VatValue
            };

            var detailList = new List<StockOutReturnDetailTypeVm>();
            var serial = 1;
            foreach (var item in model.StockOutReturnDetailList)
            {
                var detail = new StockOutReturnDetailTypeVm();
                detail.Remarks = item.Remarks;
                detail.BatchNumber = item.BatchNumber;
                detail.ConsumerPrice = item.ConsumerPrice;
                detail.CostPrice = item.CostPrice;
                detail.ActionDate = DateTime.Now;
                detail.ActionType = model.RequestId == 0 ? "I" : "U";
                detail.DocHeaderId = null;
                detail.Hide = false;
                detail.ItemId = item.ItemId;
                detail.Notes = "";
                detail.ItemPackageId = item.ItemPackageId;
                detail.ExpireDate = item.ExpireDate;
                detail.Price = item.Price;
                detail.Quantity = item.Quantity;
                detail.StockOutQuantity = item.StockOutQuantity;
                detail.Value = item.Value;
                detail.TotalValue = item.TotalValue;
                detail.TotalPrice = item.TotalPrice;
                detail.VatValue = item.VatValue;
                detail.NetValue = item.NetValue;
                detail.DiscountPercent = item.DiscountPercent;
                detail.AddedDiscountPercent = item.AddedDiscountPercent;
                detail.AddedDiscountValue = item.AddedDiscountValue;
                detail.DiscountValue = item.DiscountValue;
                detail.Serial = serial;
                detail.StockOutHeaderId = item.StockOutHeaderId;
                detail.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");

                detailList.Add(detail);
                serial++;
            }

            if (model.RequestId == 0)
            {
                result = _requestService.Request_AddRequestStockOutReturn(8, null, UserName, UserId, IPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;

                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.StockOutReturnHeadersRequest, null, SerializeObject(header), requestId);
                _logService.AddLog(LogData.StockOutReturnDetailsRequest, null, SerializeObject(detailList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestStockOutReturn(8, model.RequestId, UserName, UserId, IPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;


                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.StockOutReturnHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.StockOutReturnDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.StockOutReturnHeadersRequest, oldHeader, SerializeObject(header), model.RequestId);
                _logService.AddLog(LogData.StockOutReturnDetailsRequest, oldDetail, SerializeObject(detailList), model.RequestId);
            }
            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _requestService.Request_DeleteRequest(id);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Json(new { success = false, message = "طلب الارجاع مربوط عليه بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }

        public JsonResult GetClientName(string term)
        {
            var supplierList = _clientService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                ClientName = x.NameArab,
                ClientId = x.BaseId
            }).Take(20).ToList();
            return Json(supplierList);
        }

        public JsonResult GetClientId(int term)
        {
            var supplierList = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                ClientName = x.NameArab,
                ClientId = x.BaseId
            }).Take(20).ToList();
            return Json(supplierList);
        }
    }
}