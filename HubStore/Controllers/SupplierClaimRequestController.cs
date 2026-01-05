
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
    public class SupplierClaimRequestController : Controller
    {
        private readonly ISupplierService _supplierService;
        private readonly ISupplierClaimDetailService _supplierClaimDetailService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly ISupplierClaimContentService _supplierClaimContentService;
        private readonly IRequestService _requestService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IDocDetailService _docDetailService;
        private readonly ILogService _logService;

        public SupplierClaimRequestController(ISupplierService supplierService, ISupplierClaimDetailService supplierClaimDetailService, IPurchaseOrderHeaderService purchaseOrderHeaderService, ISupplierClaimContentService supplierClaimContentService, IRequestService requestService, ISupplierClaimHeaderService supplierClaimHeaderService, IStockInDetailService stockInDetailService, ISupplierInvoiceDetailService supplierInvoiceDetailService, IBranchService branchService, IShipmentTypeService shipmentTypeService, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService, IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService, IStockInReturnHeaderService stockInReturnHeaderService, IStockInReturnDetailService stockInReturnDetailService, IDocDetailService docDetailService,ILogService logService)
        {
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _docDetailService = docDetailService;
            _logService = logService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _shipmentTypeService = shipmentTypeService;
            _branchService = branchService;
            _supplierService = supplierService;
            _supplierClaimDetailService = supplierClaimDetailService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _supplierClaimContentService = supplierClaimContentService;
            _requestService = requestService;
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _stockInDetailService = stockInDetailService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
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
            var data = DataSourceLoader.Load(_supplierClaimHeaderService.GetSupplierClaimForHeader(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }

        public IActionResult Save(int id)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var model = new SupplierClaimVm();
            //model.UserCanDoDto = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};

            model.RequestId = id;
            model.DocDate = DateTime.Today.ToString("dd/MM/yyyy");
            var content = _supplierClaimContentService.GetAll().AsQueryable().OrderBy(x => x.Order).ToList();
            model.SupplierClaimContents = content;
            if (id == 0)
            {
                model.BaseId = 0;
                model.WithdrawTaxValue = _supplierClaimContentService.GetAll().AsQueryable().Where(x => x.BaseId == 6).Select(s => s.DefaultValue).FirstOrDefault() ?? 0;
                return View(model);
            }
            else
            {
                //var dataTable = _requestService.Request_GetRequestList(5, UserId);

                var header = _supplierClaimHeaderService.GetRequestHeader(id);
                var detail = _supplierClaimDetailService.GetRequestDetail(id);
                model.SupplierId = header.SupplierId;
                model.SupplierName = header.SupplierName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate.ToString("dd/MM/yyyy");
                model.Remarks = header.Remarks;
                model.ReturnTotal = header.ReturnTotal;
                model.ReturnStockTotal = header.ReturnStockTotal;
                model.DeductionTotal = header.DeductionTotal;
                model.InvoiceTotal = header.InvoiceTotal;
                model.TotalAfterDeduction = header.TotalAfterDeduction;
                model.WithdrawTaxValue = _supplierClaimContentService.GetAll().AsQueryable().Where(x => x.BaseId == 6).Select(s => s.DefaultValue).FirstOrDefault() ?? 0;
                model.DocHeaderId = header.DocHeaderId;
                var photos = _docDetailService.GetPhotos(header.DocHeaderId.GetValueOrDefault()).ToList();
                model.Photos = photos;

                model.InvoiceSupplierClaimVm = (from claimDetail in detail.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 1)
                                                join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on claimDetail.PurchaseOrderId equals po.BaseId
                                                join invoieHeader in _supplierInvoiceHeaderService.GetAll().ToList() on claimDetail.DocId equals invoieHeader.BaseId
                                                select new InvoiceSupplierClaimVm
                                                {
                                                    DocType = claimDetail.SupplierClaimDocTypeId,
                                                    InvoiceId = claimDetail.DocId,
                                                    PurchaseOrderId = claimDetail.PurchaseOrderId,
                                                    ItemCount = claimDetail.ItemsCount,
                                                    TotalValue = claimDetail.ItemsValue,
                                                    Reference = claimDetail.Remarks,
                                                    PoReceiptId = po.ReceiptId,
                                                    DocReceiptId = invoieHeader.ReceiptId
                                                }).ToList();

                model.ReturnSupplierClaimVm = (from claimDetail in detail.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 2)
                                               join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on claimDetail.PurchaseOrderId equals po.BaseId
                                               select new ReturnSupplierClaimVm()
                                               {
                                                   DocType = claimDetail.SupplierClaimDocTypeId,
                                                   ReturnId = claimDetail.DocId,
                                                   PurchaseOrderId = claimDetail.PurchaseOrderId,
                                                   ItemCount = claimDetail.ItemsCount,
                                                   TotalValue = claimDetail.ItemsValue,
                                                   Reference = claimDetail.Remarks,
                                                   PoReceiptId = po.ReceiptId,
                                                   //DocReceiptId =
                                               }).ToList();

                model.ReturnStockSupplierClaimVm = (from claimDetail in detail.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 3)
                                                    join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on claimDetail.PurchaseOrderId equals po.BaseId
                                                    select new ReturnSupplierClaimVm()
                                                    {
                                                        DocType = claimDetail.SupplierClaimDocTypeId,
                                                        ReturnId = claimDetail.DocId,
                                                        PurchaseOrderId = claimDetail.PurchaseOrderId,
                                                        ItemCount = claimDetail.ItemsCount,
                                                        TotalValue = claimDetail.ItemsValue,
                                                        Reference = claimDetail.Remarks,
                                                        PoReceiptId = po.ReceiptId
                                                    }).ToList();


                var contentDetail = detail.Where(w => w.ContentTypeId != null).Select(x => new SupplierClaimContent()
                {
                    BaseId = Convert.ToInt32(x.ContentTypeId),
                    DefaultValue = x.ContentValue
                }).ToList();

                var claimContents = from supplierClaimDetail in _supplierClaimContentService.GetAll().AsEnumerable()
                                    join claimDetail in contentDetail on supplierClaimDetail.BaseId equals claimDetail.BaseId into claimDetailList
                                    from claimDetail in claimDetailList.DefaultIfEmpty()
                                    select new SupplierClaimContent()
                                    {
                                        BaseId = Convert.ToInt32(supplierClaimDetail.BaseId),
                                        NameArab = supplierClaimDetail.NameArab,
                                        DefaultValue = claimDetail == null ? 0 : claimDetail.DefaultValue
                                    };
                model.SupplierClaimContents = claimContents.ToList();




            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(SupplierClaimVm supplierClaimVm)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();


            //Header
            var supplierClaimHeaderType = new SupplierClaimHeaderType
            {
                Remarks = supplierClaimVm.Remarks,
                Notes = "",
                DocDate = DateTime.ParseExact(supplierClaimVm.DocDate, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                EntryDate = DateTime.Now,
                SupplierId = supplierClaimVm.SupplierId,
                ActionDate = DateTime.Now,
                Hide = false,
                ActionType = supplierClaimVm.RequestId == 0 ? "I" : "U",
                UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";"),
                DocHeaderId = supplierClaimVm.DocHeaderId,
                ReturnTotal = supplierClaimVm.ReturnTotal,
                ReturnStockTotal = supplierClaimVm.ReturnStockTotal,
                DeductionTotal = supplierClaimVm.DeductionTotal,
                TotalAfterDeduction = supplierClaimVm.TotalAfterDeduction,
                InvoiceTotal = supplierClaimVm.InvoiceTotal,
                IsClosed = false,
            };

            //Detail
            var modelList = new List<SupplierClaimDetailType>();
            var serial = 1;

            if (supplierClaimVm.InvoiceSupplierClaimVm != null)
            {
                foreach (var invoice in supplierClaimVm.InvoiceSupplierClaimVm)
                {
                    var model = new SupplierClaimDetailType();
                    model.Remarks = invoice.Reference;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = supplierClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = null;
                    model.ContentValue = 0;
                    model.DocHeaderId = supplierClaimVm.DocHeaderId;
                    model.DocId = invoice.InvoiceId;
                    model.ItemsCount = invoice.ItemCount;
                    model.ItemsValue = invoice.TotalValue;
                    model.Hide = false;
                    model.Notes = "";
                    model.PurchaseOrderId = invoice.PurchaseOrderId;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.SupplierClaimDocTypeId = 1; // فاتورة
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (supplierClaimVm.ReturnSupplierClaimVm != null)
            {
                foreach (var myReturn in supplierClaimVm.ReturnSupplierClaimVm)
                {
                    var model = new SupplierClaimDetailType();
                    model.Remarks = myReturn.Reference;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = supplierClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = null;
                    model.ContentValue = 0;
                    model.DocHeaderId = supplierClaimVm.DocHeaderId;
                    model.DocId = myReturn.ReturnId;
                    model.ItemsCount = myReturn.ItemCount;
                    model.ItemsValue = myReturn.TotalValue;
                    model.Hide = false;
                    model.Notes = "";
                    model.PurchaseOrderId = myReturn.PurchaseOrderId;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.SupplierClaimDocTypeId = 2; // كمية لم يتم استلامها
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (supplierClaimVm.ReturnStockSupplierClaimVm != null)
            {
                foreach (var myReturn in supplierClaimVm.ReturnStockSupplierClaimVm)
                {
                    var model = new SupplierClaimDetailType();
                    model.Remarks = myReturn.Reference;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = supplierClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = null;
                    model.ContentValue = 0;
                    model.DocHeaderId = supplierClaimVm.DocHeaderId;
                    model.DocId = myReturn.ReturnId;
                    model.ItemsCount = myReturn.ItemCount;
                    model.ItemsValue = myReturn.TotalValue;
                    model.Hide = false;
                    model.Notes = "";
                    model.PurchaseOrderId = myReturn.PurchaseOrderId;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.SupplierClaimDocTypeId = 3; // مرتجع
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (supplierClaimVm.SupplierClaimContents != null)
            {
                foreach (var content in supplierClaimVm.SupplierClaimContents.Where(x => x.DefaultValue > 0))
                {
                    var model = new SupplierClaimDetailType();
                    model.Remarks = supplierClaimVm.Remarks;
                    model.ActionDate = DateTime.Now;
                    model.ActionType = supplierClaimVm.RequestId == 0 ? "I" : "U";
                    model.ContentTypeId = content.BaseId;
                    model.ContentValue = content.DefaultValue;
                    model.DocHeaderId = supplierClaimVm.DocHeaderId;
                    model.DocId = null;
                    model.Hide = false;
                    model.ItemsCount = null;
                    if (model.ContentTypeId == 6)
                    {
                        model.ItemsValue = supplierClaimVm.GovernmentalTax;
                    }
                    else
                    {
                        model.ItemsValue = content.DefaultValue;
                    }
                    model.Notes = "";
                    model.PurchaseOrderId = null;
                    model.Serial = serial;
                    model.ActionDate = DateTime.Now;
                    model.SupplierClaimDocTypeId = null;
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    modelList.Add(model);
                    serial++;
                }
            }

            if (supplierClaimVm.RequestId == 0)
            {
                result = _requestService.Request_AddRequestSupplierClaim(5, null, UserName, UserId, IPAddress, supplierClaimHeaderType.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.SupplierClaimHeadersRequest, null, SerializeObject(supplierClaimHeaderType), requestId);
                _logService.AddLog(LogData.SupplierClaimDetailsRequest, null, SerializeObject(modelList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestSupplierClaim(5, supplierClaimVm.RequestId, UserName, UserId, IPAddress, supplierClaimHeaderType.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == supplierClaimVm.RequestId && x.RequestDefId == RequestData.SupplierClaimHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == supplierClaimVm.RequestId && x.RequestDefId == RequestData.SupplierClaimDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.SupplierClaimHeadersRequest, oldHeader, SerializeObject(supplierClaimHeaderType), supplierClaimVm.RequestId);
                _logService.AddLog(LogData.SupplierClaimDetailsRequest, oldDetail, SerializeObject(modelList), supplierClaimVm.RequestId);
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


        public IActionResult UploadPhotos(IList<IFormFile> files, int? docId)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var transactionTypeId = TransactionTypeData.SupplierClaim;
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

        public IActionResult SupplierClaimDimmed(int DocId, int TransactionTypeId)
        {
            var myData = _supplierClaimHeaderService.GetDimmedData(DocId, TransactionTypeId);
            return View(myData);
        }

        public IActionResult Supplier_ClaimDimmed(int DocId, int TransactionTypeId)
        {
            var myData = _supplierInvoiceHeaderService.ReadInvoiceHeader(DocId, TransactionTypeId);
            return View(myData);
        }

        public IActionResult PurchaseOrderReturnDimmed(int purchaseOrderId, int supplierId)
        {
            var myData = _purchaseOrderReturnHeaderService.GetPurchaseOrderReturnHeader(purchaseOrderId, supplierId);
            return View(myData);
        }

        public IActionResult StockInReturnDimmed(int purchaseOrderId, int supplierId)
        {
            var myData = _stockInReturnHeaderService.GetStockInReturnHeader(purchaseOrderId, supplierId);
            return View(myData);
        }
        public IActionResult ReadReturnInvoiceClaim(DataSourceLoadOptions loadOptions, int purchaseOrderId, int supplierId)
        {
            var myData = _supplierClaimDetailService.GetReturnAndInvoiceForClaim(purchaseOrderId, supplierId);
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult GetPurchaseOrderForSupplier(int id)
        {
            var poList =
                from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.SupplierId == id && x.Closed == false)
                join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                join shipmentType in _shipmentTypeService.GetAll().AsQueryable() on po.ShipmentTypeId equals shipmentType.BaseId into shipmentTypeList
                from shipmentType in shipmentTypeList.DefaultIfEmpty()
                join supplier in _supplierService.GetAll().AsQueryable() on po.SupplierId equals supplier.BaseId
                where branch.BranchClassificationId != 2
                select new PurchaseOrderHeaderDto
                {
                    ReceiptId = po.ReceiptId,
                    BaseId = po.BaseId,
                    BranchId = po.BranchId,
                    BranchName = branch.Name_Arab,
                    DocDate = po.DocDate,
                    DeliveryDate = po.DeliveryDate,
                    ShipmentTypeId = po.ShipmentTypeId,
                    SupplierId = po.SupplierId,
                    TotalValue = po.TotalValue,
                    SupplierName = supplier.Name_Arab,
                    ShipmentTypeName = shipmentType.NameArab,
                    RemarksArab = po.RemarksArab
                };
            return Json(poList);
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


        public JsonResult NoWithholdingTaxChecker(int supplierId)
        {
            var tax = 1;
            var supplierNoTax = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == supplierId).Select(x => x.NoWithholdingTax).FirstOrDefault();
            if (supplierNoTax == true)
            {
                tax = 0;
            }
            return Json(new { tax = tax });
        }

    }
}