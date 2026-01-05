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
    public class ClientInvoiceRequestController : Controller
    {
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IClientInvoiceDetailService _clientInvoiceDetailService;
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IItemService _itemService;
        private readonly IBranchService _branchService;
        private readonly ILogService _logService;

        public ClientInvoiceRequestController(IClientInvoiceHeaderService clientInvoiceHeaderService, IClientInvoiceDetailService clientInvoiceDetailService, IRequestService requestService, IClientService clientService, ISellOrderHeaderService sellOrderHeaderService, ITransactionTypeService transactionTypeService, ISystemUtilityService systemUtilityService, IStockOutHeaderService stockOutHeaderService, IItemService itemService, IBranchService branchService,ILogService logService)
        {
            _branchService = branchService;
            _logService = logService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientInvoiceDetailService = clientInvoiceDetailService;
            _requestService = requestService;
            _clientService = clientService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _transactionTypeService = transactionTypeService;
            _systemUtilityService = systemUtilityService;
            _stockOutHeaderService = stockOutHeaderService;
            _itemService = itemService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Read(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var data = DataSourceLoader.Load(_clientInvoiceHeaderService.GetInvoiceForHeader(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }

        public IActionResult ReadSo(DataSourceLoadOptions loadOptions, int clientId, int branchId)
        {
            var myData = _sellOrderHeaderService.GetSellOrders().Where(x => x.ClientId == clientId && x.BranchId == branchId && (x.StatusId == 1 || x.StatusId == 2)).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult GetStockOutHeaders(DataSourceLoadOptions loadOptions, int sellOrderId)
        {
            var data = DataSourceLoader.Load(_stockOutHeaderService.GetStockOutHeaderById(sellOrderId), loadOptions);
            return Json(data);
        }

        public IActionResult GetStockOutDetail(DataSourceLoadOptions loadOptions, int stockOutHeaderId, int sellOrderId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var data = DataSourceLoader.Load(_clientInvoiceDetailService.GetStockOutDetail(stockOutHeaderId, userId, sellOrderId), loadOptions);
            return Json(data);
        }

        public IActionResult GetAllStockOutDetail(int sellOrderId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var data = _clientInvoiceDetailService.GetAllStockOutDetail(userId, sellOrderId);
            return Json(data);
        }

        public IActionResult ReadSoDetail(DataSourceLoadOptions loadOptions, int sellOrderId, int RequestId)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (RequestId == 0)
            {
                var myData = _clientInvoiceDetailService.GetSoDetailForInvoice(sellOrderId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
            else
            {
                var myData = _clientInvoiceDetailService.GetSoDetailForEditInvoice(sellOrderId, RequestId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
        }

        public IActionResult Save(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var invoiceHeader = _clientInvoiceHeaderService.GetAll().AsQueryable()
                .FirstOrDefault(x => x.BaseId == id);
            var invoiceDetail = _clientInvoiceDetailService.GetAll().AsQueryable().Where(x => x.ClientInvoiceHeaderId == id).ToList();
            var model = new ClientInvoiceVm();
            model.BranchList = _branchService.GetAll().AsQueryable().Where(x => x.BaseId > 0).Select(x => new BranchVM { BaseId = x.BaseId, Name_Arab = x.Name_Arab }).ToList();
            model.RequestId = id;
            model.DocDate = DateTime.Today;

            if (id == 0)
            {
                model.TransactionTypeList = _transactionTypeService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == 6).ToList();
                model.SellOrderId = 0;

                return View(model);
            }
            else
            {
                var header = _clientInvoiceHeaderService.GetRequestHeader(id);
                model.ClientId = header.ClientId;
                model.ClientName = header.ClientName;
                model.DocDate = header.DocDate;
                model.EntryDate = header.EntryDate;
                model.Remarks = header.Remarks;
                model.Reference = header.Reference;
                model.SellOrderId = header.SellOrderId;
                model.VatValue = header.VatValue;
                model.TotalValue = header.TotalValue;
                model.BranchId = header.BranchId;
                model.NetValue = header.NetValue;
                model.ClientInvoiceDetail = _clientInvoiceDetailService.GetRequestDetails(id, userId, header.SellOrderId);

                return View(model);
            }
        }


        [HttpPost]
        public IActionResult Save(ClientInvoiceVm invoiceVm)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var myVatValue = _systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1)
                .Select(s => s.UtilityValue).FirstOrDefault();
            var vat = Convert.ToDecimal(myVatValue);
            var result = new RequestResultVm();
            var PromotionCounter = 0;

            var modelList = new List<ClientInvoiceDetailType>();
            var serial = 1;
            foreach (var item in invoiceVm.ClientInvoiceDetail)
            {
                //var isNoVat = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.NoVat).FirstOrDefault();
                //decimal totalPrice = 0;

                //var totalValue = item.Quantity * item.ConsumerPrice;
                //var discountValue = totalValue * (item.DiscountPercent / 100);
                //var addedDiscountValue = (totalValue - discountValue) * (item.AddedDiscountPercent / 100);
                //var totalPriceVat = (totalValue - discountValue - addedDiscountValue) * (1 - vat);
                //var totalPriceNoVat = (totalValue - discountValue - addedDiscountValue);
                //totalPrice = isNoVat == true ? totalPriceNoVat : totalPriceVat;
                //var vatValue = totalValue - discountValue - addedDiscountValue - totalPrice;
                //var netValue = totalValue + vatValue;

                var model = new ClientInvoiceDetailType
                {
                    ItemId = item.ItemId,
                    ActionDate = DateTime.Now,
                    ActionType = invoiceVm.RequestId == 0 ? "I" : "U",
                    DocHeaderId = null,
                    Hide = false,
                    Notes = "",
                    ItemPackageId = item.ItemPackageId,
                    TotalValue = item.TotalValue,
                    Value = item.TotalValue,
                    DiscountValue = item.DiscountValue,
                    AddedDiscountValue = item.AddedDiscountValue,
                    TotalPrice = item.TotalPrice,
                    VatValue = item.VatValue,
                    NetValue = item.NetValue,
                    BatchNumber = item.BatchNumber,
                    ExpireDate = item.ExpireDate,
                    ConsumerPrice = item.ConsumerPrice,
                    StockOutHeaderId = item.StockOutHeaderId,
                    StockOutDetailId = item.StockOutDetailId,
                    Quantity = item.Quantity,
                    BonusQuantity = item.BonusQuantity,
                    Remarks = invoiceVm.Remarks,
                    Serial = serial,
                    AddedDiscountPercent = item.AddedDiscountPercent,
                    DiscountPercent = item.DiscountPercent,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";")
                };
                serial++;
                modelList.Add(model);

                // For Promotion
                var IsPromoted = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.IsPromoted).FirstOrDefault();

                if (IsPromoted == true)
                    PromotionCounter++;
            }

            var clientInvoiceHeader = new ClientInvoiceHeaderType()
            {
                BranchId = invoiceVm.BranchId,
                SellOrderId = invoiceVm.SellOrderId,
                ClientId = invoiceVm.ClientId,
                EntryDate = DateTime.Now,
                DocDate = invoiceVm.DocDate.Date,
                TotalValue = modelList.Sum(x => x.TotalValue),
                NetValue = modelList.Sum(x => x.NetValue),
                VatValue = modelList.Sum(x => x.VatValue),
                TotalDiscount = modelList.Sum(x => x.DiscountValue),
                TotalAddedDiscount = modelList.Sum(x => x.AddedDiscountValue),
                TotalPrice = modelList.Sum(x => x.TotalPrice),
                IsDeleted = false,
                Reference = invoiceVm.Reference,
                Remarks = invoiceVm.Remarks,
                Notes = "",
                Hide = false,
                DocHeaderId = null,
                ActionDate = DateTime.Now,
                ActionType = invoiceVm.RequestId == 0 ? "I" : "U",
                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";"),
                InvIsBonus = (PromotionCounter == invoiceVm.ClientInvoiceDetail.Count()) ? true : false
            };

            if (invoiceVm.RequestId == 0)
            {
                result = _requestService.Request_AddRequestClientInvoice(9, null, userName, userId, iPAddress, clientInvoiceHeader.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.ClientInvoiceHeadersRequest, null, SerializeObject(clientInvoiceHeader), requestId);
                _logService.AddLog(LogData.ClientInvoiceDetailsRequest, null, SerializeObject(modelList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestClientInvoice(9, invoiceVm.RequestId, userName, userId, iPAddress, clientInvoiceHeader.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == invoiceVm.RequestId && x.RequestDefId == RequestData.ClientInvoiceHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == invoiceVm.RequestId && x.RequestDefId == RequestData.ClientInvoiceDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.ClientInvoiceHeadersRequest, oldHeader, SerializeObject(clientInvoiceHeader), invoiceVm.RequestId);
                _logService.AddLog(LogData.ClientInvoiceDetailsRequest, oldDetail, SerializeObject(modelList), invoiceVm.RequestId);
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
                return Json(new { success = false, message = "عفواً الفاتورة مربوط عليها بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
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
                ClientName = x.NameArab,
                ClientId = x.BaseId
            }).Take(20).ToList();
            return Json(clientList);
        }
    }
}