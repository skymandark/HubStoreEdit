using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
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
    public class ClientClaimRequestController : Controller
    {
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IClientClaimDetailService _clientClaimDetailService;
        private readonly IClientService _clientService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly IClientClaimContentService _clientClaimContentService;
        private readonly IClientClaimHeaderService _clientClaimHeaderService;
        private readonly IRequestService _requestService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly ILogService _logService;

        public ClientClaimRequestController(IClientInvoiceHeaderService clientInvoiceHeaderService, IClientClaimDetailService clientClaimDetailService, IClientService clientService, ITransactionTypeService transactionTypeService, IClientClaimContentService clientClaimContentService, IClientClaimHeaderService clientClaimHeaderService, IRequestService requestService, ISellOrderHeaderService sellOrderHeaderService, IStockOutReturnHeaderService stockOutReturnHeaderService,ILogService logService)
        {
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _logService = logService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientClaimDetailService = clientClaimDetailService;
            _clientService = clientService;
            _transactionTypeService = transactionTypeService;
            _clientClaimContentService = clientClaimContentService;
            _clientClaimHeaderService = clientClaimHeaderService;
            _requestService = requestService;
            _sellOrderHeaderService = sellOrderHeaderService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Read(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var data = DataSourceLoader.Load(_clientClaimHeaderService.GetClientClaimForHeader(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }

        public IActionResult ReadCo(DataSourceLoadOptions loadOptions, int clientId)
        {
            var myData = _sellOrderHeaderService.GetSellOrders().Where(x => x.ClientId == clientId && x.BranchClassificationId != 2).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult Save(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var model = new ClientClaimVm();
            //model.UserCanDoDto =  new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            model.RequestId = id;
            model.DocDate = DateTime.Today.ToString("dd/MM/yyyy");
            var content = _clientClaimContentService.GetAll().AsQueryable().OrderBy(x => x.Order).ToList();
            model.ClientClaimContents = content;
            if (id == 0)
            {
                model.BaseId = 0;
                return View(model);
            }
            else
            {

                var header = _clientClaimHeaderService.GetRequestHeader(id);
                var detail = _clientClaimDetailService.GetRequestDetail(id);
                model.ClientId = header.ClientId;
                model.ClientName = header.ClientName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate.ToString("dd/MM/yyyy");
                model.Remarks = header.Remarks;
                model.ReturnTotal = header.ReturnTotal;
                model.DeductionTotal = header.DeductionTotal;
                model.InvoiceTotal = header.InvoiceTotal;
                model.TotalAfterDeduction = header.TotalAfterDeduction;
                model.CashValue = header.CashValue;
                model.ChequeValue = header.ChequeValue;

                model.InvoiceClientClaimVm = (from invoice in detail.Where(w => w.ContentTypeId == null && w.TransactionTypeId == 8)
                                              join sellOrder in _sellOrderHeaderService.GetAll().ToList() on invoice.SellOrderId equals sellOrder.BaseId
                                              join clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().ToList() on invoice.DocId equals clientInvoiceHeader.BaseId
                                              select new InvoiceClientClaimVm
                                              {
                                                  SellOrderReceiptId = sellOrder.ReceiptId,
                                                  ReceiptDocId = clientInvoiceHeader.ReceiptId,
                                                  DocType = invoice.TransactionTypeId,
                                                  InvoiceId = invoice.DocId,
                                                  SellOrderId = invoice.SellOrderId,
                                                  ItemCount = invoice.ItemsCount,
                                                  TotalValue = invoice.ItemsValue,
                                                  Reference = invoice.Remarks,

                                              }).ToList();

                model.ReturnClientClaimVm = (from Return in detail.Where(w => w.ContentTypeId == null && w.TransactionTypeId == 9)
                                             join sellOrder in _sellOrderHeaderService.GetAll().ToList() on Return.SellOrderId equals sellOrder.BaseId
                                             join stockOutReturn in _stockOutReturnHeaderService.GetAll().ToList() on Return.DocId equals stockOutReturn.BaseId
                                             select new ReturnClientClaimVm()
                                             {
                                                 SellOrderReceiptId = sellOrder.ReceiptId,
                                                 DocType = Return.TransactionTypeId,
                                                 ReturnId = Return.DocId,
                                                 SellOrderId = Return.SellOrderId,
                                                 ItemCount = Return.ItemsCount,
                                                 TotalValue = Return.ItemsValue,
                                                 Reference = Return.Remarks,
                                                 ReceiptDocId = stockOutReturn.ReceiptId
                                             }).ToList();

                var contentDetail = detail.Where(w => w.ContentTypeId != null).Select(x => new SupplierClaimContent()
                {
                    BaseId = Convert.ToInt32(x.ContentTypeId),
                    DefaultValue = x.ContentValue
                }).ToList();

                var claimContents = from supplierClaimDetail in _clientClaimContentService.GetAll().AsEnumerable()
                                    join claimDetail in contentDetail on supplierClaimDetail.BaseId equals claimDetail.BaseId into claimDetailList
                                    from claimDetail in claimDetailList.DefaultIfEmpty()
                                    select new ClientClaimContent()
                                    {
                                        BaseId = Convert.ToInt32(supplierClaimDetail.BaseId),
                                        NameArab = supplierClaimDetail.NameArab,
                                        DefaultValue = claimDetail == null ? 0 : claimDetail.DefaultValue
                                    };
                model.ClientClaimContents = claimContents.ToList();
            }
            return View(model);
        }



        [HttpPost]
        public IActionResult Save(ClientClaimVm clientClaimVm)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();


            //Header
            var supplierClaimHeaderType = new ClientClaimHeaderType()
            {
                Remarks = clientClaimVm.Remarks,
                Notes = "",
                DocDate = DateTime.ParseExact(clientClaimVm.DocDate, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                EntryDate = DateTime.Now,
                ClientId = clientClaimVm.ClientId,
                ActionDate = DateTime.Now,
                Hide = false,
                ActionType = clientClaimVm.RequestId == 0 ? "I" : "U",
                UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";"),
                DocHeaderId = null,
                ReturnTotal = clientClaimVm.ReturnTotal,
                DeductionTotal = clientClaimVm.DeductionTotal,
                TotalAfterDeduction = clientClaimVm.TotalAfterDeduction,
                InvoiceTotal = clientClaimVm.InvoiceTotal,
                IsClosed = false,
                CashValue = clientClaimVm.CashValue,
                ChequeValue = clientClaimVm.ChequeValue
            };

            //Detail
            var modelList = new List<ClientClaimDetailType>();
            var serial = 1;

            if (clientClaimVm.InvoiceClientClaimVm != null)
            {
                foreach (var invoice in clientClaimVm.InvoiceClientClaimVm)
                {
                    var model = new ClientClaimDetailType();
                    model.Remarks = invoice.Reference;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = clientClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = null;
                    model.ContentValue = 0;
                    model.DocHeaderId = null;
                    model.DocId = invoice.InvoiceId;
                    model.ItemsCount = invoice.ItemCount;
                    model.ItemsValue = invoice.TotalValue;
                    model.Hide = false;
                    model.Notes = "";
                    model.SellOrderId = invoice.SellOrderId;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.TransactionTypeId = 8; // فاتورة
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (clientClaimVm.ReturnClientClaimVm != null)
            {
                foreach (var myReturn in clientClaimVm.ReturnClientClaimVm)
                {
                    var model = new ClientClaimDetailType();
                    model.Remarks = myReturn.Reference;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = clientClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = null;
                    model.ContentValue = 0;
                    model.DocHeaderId = null;
                    model.DocId = myReturn.ReturnId;
                    model.ItemsCount = myReturn.ItemCount;
                    model.ItemsValue = myReturn.TotalValue;
                    model.Hide = false;
                    model.Notes = "";
                    model.SellOrderId = myReturn.SellOrderId;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.TransactionTypeId = 9; // مرتجع
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (clientClaimVm.ClientClaimContents != null)
            {
                foreach (var content in clientClaimVm.ClientClaimContents.Where(x => x.DefaultValue > 0))
                {
                    var model = new ClientClaimDetailType();
                    model.Remarks = clientClaimVm.Remarks;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = clientClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = content.BaseId;
                    model.ContentValue = content.DefaultValue;
                    model.DocHeaderId = null;
                    model.DocId = null;
                    model.Hide = false;
                    model.ItemsCount = null;
                    if (model.ContentTypeId == 6)
                    {
                        //model.ItemsValue = clientClaimVm.GovernmentalTax;
                    }
                    else
                    {
                        model.ItemsValue = content.DefaultValue;
                    }
                    model.Notes = null;
                    model.SellOrderId = null;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.TransactionTypeId = null;
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (clientClaimVm.RequestId == 0)
            {
                result = _requestService.Request_AddRequestClientClaimClaim(10, null, UserName, UserId, IPAddress, supplierClaimHeaderType.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;


                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.ClientClaimHeadersRequest, null, SerializeObject(supplierClaimHeaderType), requestId);
                _logService.AddLog(LogData.ClientClaimDetailsRequest, null, SerializeObject(modelList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestClientClaimClaim(10, clientClaimVm.RequestId, UserName, UserId, IPAddress, supplierClaimHeaderType.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;


                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == clientClaimVm.RequestId && x.RequestDefId == RequestData.ClientClaimHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == clientClaimVm.RequestId && x.RequestDefId == RequestData.ClientClaimDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.ClientClaimHeadersRequest, oldHeader, SerializeObject(supplierClaimHeaderType), clientClaimVm.RequestId);
                _logService.AddLog(LogData.ClientClaimDetailsRequest, oldDetail, SerializeObject(modelList), clientClaimVm.RequestId);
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
                return Json(new { success = false, message = "عفواً المطالبة مربوط عليها بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }

        public IActionResult ReadReturnInvoiceClaim(DataSourceLoadOptions loadOptions, int sellOrderId, int clientId)
        {
            var myData = _clientClaimDetailService.GetReturnAndInvoiceForClaim(sellOrderId, clientId);
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult GetSellOrderForSupplier(int id)
        {
            var soList = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.ClientId == id && x.Closed == false).AsQueryable();
            return Json(new { data = soList.Select(a => new { Id = a.BaseId }).OrderBy(a => a.Id).ToList() });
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