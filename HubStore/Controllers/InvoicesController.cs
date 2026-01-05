using System;
using System.Collections.Generic;
using System.Linq;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;

namespace HubStore.Controllers
{
    [Authorize]
    public class InvoicesController : Controller
    {
        private readonly ISupplierInvoiceHeaderService _invoiceHeaderService;
        private readonly ISupplierInvoiceDetailService _invoiceDetailService;
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IRequestService _requestService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDocHeaderService _docHeaderService;
        private readonly IDocDetailService _docDetailService;
        private readonly IItemService _itemService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ILogService _logService;

        public InvoicesController(ISupplierInvoiceHeaderService invoiceHeaderService, ISupplierInvoiceDetailService invoiceDetailService, ISupplierService supplierService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IRequestService requestService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IWebHostEnvironment webHostEnvironment, IDocHeaderService docHeaderService, IDocDetailService docDetailService, IItemService itemService, ISupplierClaimHeaderService supplierClaimHeaderService,ILogService logService)
        {
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _logService = logService;
            _itemService = itemService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _webHostEnvironment = webHostEnvironment;
            _docHeaderService = docHeaderService;
            _docDetailService = docDetailService;
            _invoiceHeaderService = invoiceHeaderService;
            _invoiceDetailService = invoiceDetailService;
            _supplierService = supplierService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _requestService = requestService;
        }

       [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Read(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_invoiceHeaderService.GetInvoiceForHeader(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }
        public IActionResult ReadPo(DataSourceLoadOptions loadOptions, int supplierId)
        {
            // StatusId = 1 -- الكمية لم يتم استلامها أو ارتجاعها كاملة
            // StatusId = 2 -- الكمية تم استلامها أو ارتجاعها كاملة

            var myData = _purchaseOrderHeaderService.GetAllOrder()
                .Where(x => x.SupplierId == supplierId && (x.StatusId == 1 || x.StatusId == 2)).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult ReadPoDetail(DataSourceLoadOptions loadOptions, int purchaseOrderId, int IdToCheck, int RequestId)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (IdToCheck == 0)
            {
                var myData = _invoiceDetailService.GetPoDetailForInvoice(purchaseOrderId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
            else
            {
                var myData = _invoiceDetailService.GetPoDetailForEditInvoice(purchaseOrderId, RequestId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }

        }

        public IActionResult GetInvoiceDetails(DataSourceLoadOptions loadOptions, int SupplierInvoiceId)
        {
            var Data = _invoiceDetailService.GetSupplierInvoiceDetails(SupplierInvoiceId);
            var data = DataSourceLoader.Load(Data, loadOptions);
            return Json(data);


        }

        //public IActionResult ReadStockHeader(DataSourceLoadOptions loadOptions, int purchaseOrderId)
        //{
        //    var myData = _stockInHeaderService.GetStockInHeader().Where(x => x.PurchaseOrderId == purchaseOrderId).ToList();
        //    var data = DataSourceLoader.Load(myData, loadOptions);
        //    return Json(data);
        //}

        //public IActionResult ReadStockDetail(DataSourceLoadOptions loadOptions, int stockInId)
        //{
        //    var myData = _stockInDetailService.ReadPurchaseOrder(stockInId);
        //    var data = DataSourceLoader.Load(myData, loadOptions);
        //    return Json(data);
        //}
        public IActionResult Save(int id, int IsDimmed)
            {
            var userId = HttpContext.Session.GetString("UserId");
            var model = new InvoiceVm();

            model.RequestId = id;
            model.DocDate = DateTime.Today;
          //  model.DueDate = DateTime.Today;
            model.ReceiveDate = DateTime.Today;
            if (id == 0 && IsDimmed == 0)
            {
                model.IdToCheck = 0;
                model.IsDimmed = IsDimmed;
                model.PurchaseOrderId = 0;
                return View(model);
            }
            else if (id > 0 && IsDimmed == 0)
            {

                var header = _invoiceHeaderService.GetRequestHeader(id);
                model.SupplierId = header.SupplierId;
                model.SupplierName = header.SupplierName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate;
                model.Remarks = header.Remarks;
                model.Reference = header.Reference;
                model.DocHeaderId = header.DocHeaderId;
                model.SupplierInvoiceDetail = _invoiceDetailService.GetRequestDetails(id, userId, header.PurchaseOrderId);
                var photos = _docDetailService.GetPhotos(header.DocHeaderId.GetValueOrDefault()).ToList();
                model.IdToCheck = id;
                model.Photos = photos;
                model.PurchaseOrderId = header.PurchaseOrderId;
                model.IsDimmed = IsDimmed;
                model.ReceiveDate = header.ReceiveDate;
                model.DueDate = header.DueDate;
                model.DueDaysNumber = header.DueDaysNumber;
                return View(model);
            }

            else if (id > 0 && IsDimmed == 1)
            {
                var Data = _supplierClaimHeaderService.GetDimmedData(id, 1);
                model.SupplierInvoiceId = Data.BaseId;
                model.BranchId = Data.BranchId;
                model.BranchName = Data.BranchName;
                model.DocDate = Data.DocDate;
                model.EntryDate = Data.EntryDate;
                model.Reference = Data.Reference;
                model.Remarks = Data.Remarks;
                model.PurchaseOrderId = Data.PurchaseOrderId;
                model.SupplierName = Data.SupplierName;
                model.SupplierId = Data.SupplierId;
                model.IsDimmed = IsDimmed;
               // model.ReceiptId = Data.PoReceiptId;
                return View(model);

            }

            else
                return View(model);
        }

        [HttpPost]
        public IActionResult Save(InvoiceVm invoiceVm)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();
            var VatValue = VatValueVm.VatValue();
            var branchId = _purchaseOrderHeaderService.GetAll().AsQueryable()
                .Where(x => x.BaseId == invoiceVm.PurchaseOrderId).Select(s => s.BranchId).FirstOrDefault();
            var modelList = new List<SupplierInvoiceDetailVm>();
            var serial = 1;
            foreach (var item in invoiceVm.PoInvoices)
            {
                var model = new SupplierInvoiceDetailVm();

                var ItemVatBool = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.NoVat).FirstOrDefault();

                model.ItemId = item.ItemId;
                model.ActionDate = DateTime.Now;
                model.ActionType = "I";
                model.DocHeaderId = invoiceVm.DocHeaderId;
                model.Hide = false;
                model.Notes = "";
                model.ItemPackageId = item.ItemPackageId; //----------> fuck area
                model.Price = item.Price;
                model.Quantity = item.Quantity;
                model.Remarks = invoiceVm.Remarks;
                model.Serial = serial;
                model.ActionDate = DateTime.Now;
                model.ActionType = invoiceVm.RequestId == 0 ? "I" : "U";
                model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                model.Value = item.TotalValue;
                model.DiscountPercent = item.DiscountPercent;
                model.AddedDiscountPercent = item.AddedDiscountPercent;
                model.ConsumerPrice = item.ConsumerPrice;
                model.TotalValue = item.TotalValue;
                model.DiscountValue = item.DiscountValue;
                model.AddedDiscountValue = item.AddedDiscountValue;
                model.TotalPrice = item.TotalPrice;
                model.VatValue = item.VatValue;
                model.NetValue = item.NetValue;
                model.TransactionTypeId = item.TransactionTypeId;
                model.TransactionId = item.TransactionId;
                model.TransactionDetailId = item.TransactionDetailId;
                model.ExpireDate = item.ExpireDate;
                model.BatchNumber = item.BatchNumber;
                model.BonusQuantity = item.BonusQuantity;
                serial++;
                modelList.Add(model);
            }

            var supplierInvoiceHeader = new SupplierInvoiceHeaderVm()
            {
                PurchaseOrderId =invoiceVm.PurchaseOrderId == 0 ? null : invoiceVm.PurchaseOrderId,
                SupplierId = invoiceVm.SupplierId,
                EntryDate = DateTime.Now,
                DocDate = invoiceVm.DocDate.Date,
                IsDeleted = false,
                Reference = invoiceVm.Reference,
                Remarks = invoiceVm.Remarks,
                Notes = "",
                Hide = false,
                DocHeaderId = invoiceVm.DocHeaderId,
                ActionDate = DateTime.Now,
                ActionType = invoiceVm.RequestId == 0 ? "I" : "U",
                UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";"),
                Claimed = false,
                NetValue = modelList.Sum(x => x.NetValue),
                TotalAddedDiscount = modelList.Sum(x => x.AddedDiscountValue),
                TotalDiscount = modelList.Sum(x => x.DiscountValue),
                TotalValue = modelList.Sum(x => x.TotalValue),
                VatValue = modelList.Sum(x => x.VatValue),
                BranchId = branchId,
                TotalPrice = modelList.Sum(x => x.TotalPrice),
                DueDate = invoiceVm.DueDate,
                ReceiveDate = invoiceVm.ReceiveDate

            };

            if (invoiceVm.RequestId == 0)
            {
                result = _requestService.Request_AddRequestSupplierInvoice(3, UserName, UserId, IPAddress, null, supplierInvoiceHeader.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.SupplierInvoiceHeadersRequest, null, SerializeObject(supplierInvoiceHeader), requestId);
                _logService.AddLog(LogData.SupplierInvoiceDetailsRequest, null, SerializeObject(modelList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestSupplierInvoice(3, UserName, UserId, IPAddress, invoiceVm.RequestId, supplierInvoiceHeader.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == invoiceVm.RequestId && x.RequestDefId == RequestData.SupplierInvoiceHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == invoiceVm.RequestId && x.RequestDefId == RequestData.SupplierInvoiceDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.SupplierInvoiceHeadersRequest, oldHeader, SerializeObject(supplierInvoiceHeader), invoiceVm.RequestId);
                _logService.AddLog(LogData.SupplierInvoiceDetailsRequest, oldDetail, SerializeObject(modelList), invoiceVm.RequestId);
            }
            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }

        public IActionResult GetStockInPoReturn(DataSourceLoadOptions loadOptions, int purchaseOrderId)
        {
            var data = DataSourceLoader.Load(_invoiceDetailService.GetStockInPoReturn(purchaseOrderId), loadOptions);
            return Json(data);
        }
        public IActionResult GetStockInPoReturnDetail(DataSourceLoadOptions loadOptions, int transactionTypeId, int transactionId, int purchaseOrderId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var data = DataSourceLoader.Load(_invoiceDetailService.GetStockInPoReturnDetail(transactionTypeId, transactionId, userId, purchaseOrderId), loadOptions);
            return Json(data);
        }

        public IActionResult UploadPhotos(IList<IFormFile> files, int? docId)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var transactionTypeId = TransactionTypeData.SupplierInvoice;
            try
            {
                var docHeaderId = _docDetailService.UploadFiles(files, docId, transactionTypeId, userName, iPAddress);
                return Json(new { success = true, message = "تم رفع الصور بنجاح", docHeaderId = docHeaderId });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Json(new { success = false, message = "حدث خطأ أثناء رفع الصور" });
            }
        }

        public IActionResult GetPhotos(int docId)
        {
            var photos = _docDetailService.GetPhotos(docId).Select(x => x.FileUrl).ToList();
            return Json(photos);
        }
        public IActionResult DeletePhoto(int docId)
        {
            var photo = _docDetailService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == docId);
            try
            {
                if (photo != null)
                {
                    _docDetailService.Delete(photo.BaseId);
                    return Json(new { success = true, message = "تم حذف الصورة بنجاح" });
                }
                return Json(new { success = false, message = "حدث خطأ أثناء الحذف" });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Json(new { success = false, message = "حدث خطأ أثناء الحذف" });
            }
        }
        public IActionResult DownloadFile(int id)
        {
            var photo = _docDetailService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            return File(photo?.Doc, "image/jpg", photo?.FileName);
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

        public JsonResult GetSupplierName(string term)
        {
            var supplierList = _supplierService.GetAll().AsQueryable().Where(x => x.Name_Arab.Contains(term)).Select(x => new
            {
                value = x.Name_Arab,
                label = x.Name_Arab,
                SupplierName = x.Name_Arab,
                SupplierId = x.BaseId
            }).Take(20).ToList();
            return Json(supplierList);
        }

        public JsonResult GetSupplierId(int term)
        {
            var supplierList = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                SupplierName = x.Name_Arab,
                SupplierId = x.BaseId
            }).Take(20).ToList();
            return Json(supplierList);
        }
    }
}