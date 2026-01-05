using System;
using System.Collections.Generic;
using System.Linq;

using DevExtreme.AspNet.Data;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Newtonsoft.Json.JsonConvert;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using HubStore.Models;
using HubStore;
using Service.Extensions;
using Service.HubStore.Helpers;
using HubStore.Helpers;
using Microsoft.AspNetCore.Hosting;

namespace MedicalStore.Controllers
{
    [Authorize]
    public class DirectInvoicesAndStockInsController : Controller
    {
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private IBranchService _branchService;
        private IShipmentTypeService _shipmentTypeService;
        private readonly IDataTempService _dataTempService;
        private readonly ISupplierService _supplierService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly IOtherService _otherService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IRequestService _requestService;
        private readonly ILogService _logService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDocHeaderService _docHeaderService;
        private readonly IDocDetailService _docDetailService;

        public DirectInvoicesAndStockInsController(
            IHttpContextAccessor httpContextAccessor,
            IPurchaseOrderDetailsService purchaseOrderDetailsService,
            IBranchService branchService,
            IShipmentTypeService shipmentTypeService,
            IDataTempService dataTempService,
            ISupplierService supplierService,
            IPurchaseOrderHeaderService purchaseOrderHeaderService,
            IItemService itemService,
            IPackageService packageService,
            IStockInDetailService stockInDetailService,
            ISupplierInvoiceDetailService supplierInvoiceDetailService,
            IOtherService otherService,
            ISystemUtilityService systemUtilityService,
            IStockInHeaderService stockInHeaderService,
            IRequestService requestService,
            ILogService logService,
            IWebHostEnvironment webHostEnvironment,
            IDocHeaderService docHeaderService,
            IDocDetailService docDetailService)
        {
            _otherService = otherService;
            _systemUtilityService = systemUtilityService;
            _stockInHeaderService = stockInHeaderService;
            _requestService = requestService;
            _logService = logService;
            _stockInDetailService = stockInDetailService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _packageService = packageService;
            _itemService = itemService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _supplierService = supplierService;
            _dataTempService = dataTempService;
            _shipmentTypeService = shipmentTypeService;
            _branchService = branchService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _docHeaderService = docHeaderService;
            _docDetailService = docDetailService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var data = DataSourceLoader.Load(_stockInHeaderService.GetDirectStockInHeader(UserId).Where(x => x.PurchaseOrderId == null).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }

        // الفلتر بتاع اسم الصنف للمورد ده على امر الشراء ده
        public IActionResult ReadFilterDx(DataSourceLoadOptions loadOptions, int supplierId, DateTime priceDate, DateTime PoDocDate, int PurchaseOrderId)
        {
            // here we passed purchaseOrder for getting the prev. StockIn Quantities when Updating the PurchaseOrder
            var dataFromDb = _purchaseOrderDetailsService.GetSupplierItemForPurchaseOrder(supplierId, priceDate, PoDocDate).AsQueryable();

            if (loadOptions.Filter != null)
            {
                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                    {
                        if (loadOptions.Filter[0].ToString() == "ItemName")
                        {
                            var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                            var items = dataFromDb.Where(item => EF.Functions.Like(item.ItemName, newTerm));
                            return Json(items);
                        }
                    }
                }
            }

            var data = DataSourceLoader.Load(dataFromDb, loadOptions);
            return Json(data);
        }

        // بتشوف هل ال temp موجود و لا لأ بتاع الأوامر المباشرة
        public IActionResult CheckIfTempExist()
        {
            return Json(new { exist = false });
        }

        public IActionResult Save(int id, int fromTemp, int doDelete)
        {
            var userId = HttpContext.Session.GetString("UserId");
            PurchaseOrderRequestVM model = new PurchaseOrderRequestVM();

            // عرض كل الفروع بدون تصفية
            model.BranchList = _branchService.GetAll()
                .AsQueryable()
                .Where(x => x.BaseId != 0)
                .OrderBy(x => x.Name_Arab) // ترتيب أبجدي للفروع
                .ToList();

            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
            model.RequestId = id;

            if (id == 0)
            {
                model = FillnewPo(model);
            }
            else
            {
                var header = _stockInHeaderService.GetDirectRequestHeader(id);

                model.PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequest()
                {
                    SupplierId = header.SupplierId.GetValueOrDefault(),
                    supplierName = header.SupplierName,
                    DocDate = header.DocDate,
                    Notes = header.Notes,
                    BranchId = header.BranchId,
                    BranchStockId = header.BranchStockId
                };

                var stockInDetail = _stockInDetailService.GetDirectStockInRequestDetails(id).Select(x => new DirectTempDataVm
                {
                    VatValue = x.VatValue,
                    TotalPrice = x.TotalPrice,
                    Quantity = x.QuantityReceived.GetValueOrDefault(),
                    BatchNumber = x.BatchNumber,
                    ExpireDate = x.ExpireDate,
                    TotalValue = x.TotalValue,
                    NetValue = x.NetValue,
                    ItemId = x.ItemId,
                    ItemName = x.ItemName,
                    BonusQuantity = x.BonusQuantity,
                    AddedDiscountPercent = x.AddedDiscountPercent,
                    AddedDiscountValue = x.AddedDiscountValue,
                    MainDiscountPercent = x.DiscountPercent,
                    MainDiscountValue = x.DiscountValue,
                    Price = x.Price,
                    PackageId = x.ItemPackageId,
                    PackageName = x.PackageName
                }).ToList();

                model.DirectTempDataList = stockInDetail;

                if (header.DocHeaderId > 0)
                {
                    try
                    {
                        var photos = _docDetailService.GetPhotos(header.DocHeaderId).ToList();
                        model.Photos = photos;
                        model.PurchaseOrderHeaderRequest.DocHeaderId = header.DocHeaderId;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }

            return View(model);
        }

        // بتحفظ الهيدر و تفاصيل الأمر المباشر فى ال temp
        [HttpPost]
        public IActionResult SendTemp(DataTempSend data)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            try
            {
                _dataTempService.PostTemp(TransactionTypeData.DirectPO_StockIn_Invoice, userId, data.Header, data.Detail, data.TempOrder, data.IsUpdate, userName, iPAddress);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return Ok();
        }

        // بتحذف ريكورد معين من ال temp الخاص بالأوامر المباشرة
        [HttpPost]
        public IActionResult RemoveTemp(int tempOrder)
        {
            var userId = HttpContext.Session.GetString("UserId");
            try
            {
                _dataTempService.DeleteTemp(TransactionTypeData.DirectPO_StockIn_Invoice, userId, tempOrder);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return Ok();
        }

        // حذف ال temp  كله الخاص بالأوامر المباشرة
        [HttpPost]
        public IActionResult ClearTempData()
        {
            var userId = HttpContext.Session.GetString("UserId");
            try
            {
                _dataTempService.ClearTempData(TransactionTypeData.DirectPO_StockIn_Invoice, userId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return Ok();
        }

        // حفظ امر الشراء و عمل اذن استلام له و اصدار فاتورة له
        [HttpPost]
        public IActionResult Save(DirectInvoicesAndStockInVm bigModel)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();
            try
            {
                var modelList = new List<StockInDetailsRequestVm>();
                var serial = 1;

                foreach (var item in bigModel.StockInDetailsRequestVm)
                {
                    var model = new StockInDetailsRequestVm();

                    var ItemVatBool = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.NoVat).FirstOrDefault();

                    model.Serial = serial;
                    model.ItemId = item.ItemId;
                    model.ItemPackageId = item.ItemPackageId;
                    model.QuantityReceived = item.QuantityReceived;
                    model.PurchaseOrderQuantity = item.PurchaseOrderQuantity;
                    model.RemarksArab = bigModel.PurchaseOrderHeaderRequest.RemarksArab;
                    model.Notes = bigModel.PurchaseOrderHeaderRequest.RemarksArab;
                    model.DocHeaderId = bigModel.stockInRequestVm.DocHeaderId;
                    model.ActionType = bigModel.RequestId == 0 ? "I" : "U";
                    model.ActionDate = DateTime.Now;
                    model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    model.Hide = false;
                    model.BonusComment = item.BonusComment;
                    model.BonusQuantity = item.BonusQuantity;
                    model.ExpireDate = item.ExpireDate;
                    model.BonusReceived = item.BonusReceived;
                    model.BonusExpireDate = item.ExpireDate;
                    model.BatchNumber = item.BatchNumber;
                    model.ConsumerPrice = Math.Round((item.TotalValue / item.QuantityReceived) ?? 0, 2);
                    model.Price = Math.Round((item.TotalValue / item.QuantityReceived) ?? 0, 2);
                    model.AddedDiscountPercent = Math.Round(item.AddedDiscountPercent, 2);
                    model.AddedDiscountValue = Math.Round(item.AddedDiscountValue, 2);
                    model.DiscountPercent = Math.Round(item.DiscountPercent, 2);
                    model.DiscountValue = Math.Round(item.DiscountValue, 2);
                    model.NetValue = Math.Round(item.NetValue, 2);
                    model.TotalValue = Math.Round(item.TotalValue, 2);
                    model.VatValue = Math.Round(item.VatValue, 2);
                    model.TotalPrice = Math.Round(item.TotalPrice, 2);
                    serial++;

                    modelList.Add(model);
                }

                var StockInH = new StockInHeaderRequestVm()
                {
                    PurchaseOrderId = bigModel.stockInRequestVm.PurchaseOrderId,
                    SupplierId = bigModel.stockInRequestVm.SupplierId.GetValueOrDefault(),
                    EntryDate = DateTime.Now,
                    DocDate = bigModel.stockInRequestVm.DocDate,
                    IsDeleted = false,
                    Notes = bigModel.stockInRequestVm.Notes,
                    Hide = false,
                    DocHeaderId = bigModel.stockInRequestVm.DocHeaderId,
                    BranchId = bigModel.PurchaseOrderHeaderRequest.BranchId,
                    ActionDate = DateTime.Now,
                    ActionType = bigModel.RequestId == 0 ? "I" : "U",
                    BranchStockId = bigModel.stockInRequestVm.BranchStockId,
                    InvoiceIssued = false,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                    TotalValue = bigModel.stockInRequestVm.TotalValue,
                    VatValue = bigModel.stockInRequestVm.VatValue,
                    NetValue = bigModel.stockInRequestVm.NetValue,
                    TotalAddedDiscount = bigModel.stockInRequestVm.TotalAddedDiscount,
                    TotalDiscount = bigModel.stockInRequestVm.TotalDiscount,
                    TotalPrice = bigModel.stockInRequestVm.TotalPrice,
                    TransactionTypeId = TransactionTypeData.DirectPO_StockIn_Invoice
                };

                if (bigModel.RequestId == 0)
                {
                    result = _requestService.Request_AddRequestDirectStockIn(13, null, userName, userId, ipAddress, StockInH.ObjectToDataTable(), modelList.ListToDataTable());
                    result.STATUS = true;

                    var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                    _logService.AddLog(LogData.DirectInvoicesAndStockInHeaderRequest, null, SerializeObject(StockInH), requestId);
                    _logService.AddLog(LogData.DirectInvoicesAndStockInDetailsRequest, null, SerializeObject(modelList), requestId);
                }
                else
                {
                    if (_requestService.GetRequestStatus(bigModel.RequestId) == RequestData.DirectStockInFinalStatus)
                    {
                        return Json(new { success = false, message = "تم الموافقة من قبل علي هذا الطلب" });
                    }
                    result = _requestService.Request_AddRequestDirectStockIn(13, bigModel.RequestId, userName, userId, ipAddress, StockInH.ObjectToDataTable(), modelList.ListToDataTable());
                    result.STATUS = true;

                    var oldHeader = _requestService.GetAll().AsQueryable()
                        .Where(x => x.RequestId == bigModel.RequestId && x.RequestDefId == RequestData.DirectStockInHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                    var detail = _requestService.GetAll().AsQueryable()
                        .Where(x => x.RequestId == bigModel.RequestId && x.RequestDefId == RequestData.DirectStockInDetailRequestDef).Select(s => s.RequestContent).ToList();
                    var oldDetail = $"[{String.Join(",", detail)}]";

                    _logService.AddLog(LogData.DirectInvoicesAndStockInHeaderRequest, oldHeader, SerializeObject(StockInH), bigModel.RequestId);
                    _logService.AddLog(LogData.DirectInvoicesAndStockInDetailsRequest, oldDetail, SerializeObject(modelList), bigModel.RequestId);
                }
                return Json(new { success = result.STATUS, message = result.MESSAGE });

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }

        // save  بتجيب الداتا الخاصة بال  عند إضافة امر شراء جديد
        public PurchaseOrderRequestVM FillnewPo(PurchaseOrderRequestVM model)
        {
            var vat = _systemUtilityService.GetID(1).UtilityValue;
            model.PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequest();
            model.PurchaseOrderHeaderRequest.DocDate = DateTime.Today;
            model.PurchaseOrderHeaderRequest.DueDate = DateTime.Today;
            model.PurchaseOrderHeaderRequest.VatPercent = Convert.ToDecimal(vat);

            // عرض كل الفروع بدون تصفية حسب المستخدم
            model.BranchList = _branchService.GetAll()
                .AsQueryable()
                .Where(x => x.BaseId != 0)
                .OrderBy(x => x.Name_Arab) // ترتيب أبجدي للفروع
                .ToList();

            return model;
        }

        // بتجيب التارجت اللى المروض يتحقق عشان يبدا ياخد خصومات من المورد ده
        public IActionResult GetSupplierTarget(int supplierId)
        {
            var supplierTarget = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == supplierId)
                .Select(x => x.Target).FirstOrDefault();
            var myPurchases = _otherService.GetSupplierTarget(supplierId);

            var supplierTargetRest = supplierTarget - myPurchases;

            var data = new SupplierTargetVm()
            {
                MyPurchases = myPurchases,
                SupplierTarget = supplierTarget,
                SupplierTargetRest = supplierTargetRest
            };
            return Json(data);
        }

        // بتجيب اسم المورد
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

        // بتجيب كود المورد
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

        // ============ Photo Upload Methods ============

        public IActionResult UploadPhotos(IList<IFormFile> files, int? docId)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var transactionTypeId = TransactionTypeData.DirectPO_StockIn_Invoice;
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

        public IActionResult GetDocHeaderId(int requestId)
        {
            var request = _requestService.GetAll().AsQueryable()
                .Where(x => x.RequestId == requestId && x.RequestDefId == RequestData.DirectStockInHeaderRequestDef)
                .Select(x => x.RequestContent)
                .FirstOrDefault();
            if (request != null)
            {
                // Assuming the content is JSON with DocHeaderId
                // Deserialize or parse
                var content = DeserializeObject<Dictionary<string, object>>(request);
                if (content.ContainsKey("DocHeaderId"))
                {
                    var docId = content["DocHeaderId"];
                    if (docId is long longVal)
                    {
                        return Json((int?)longVal);
                    }
                    else if (docId is int intVal)
                    {
                        return Json((int?)intVal);
                    }
                }
            }
            return Json((int?)null);
        }
    }
}