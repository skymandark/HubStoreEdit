using System;
using System.Collections.Generic;
using System.Linq;
using CoreOne;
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
    public class StockInRequestController : Controller
    {
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IRepository<StockInHeader> _repository;
        private readonly IBranchService _branchService;
        private readonly IRequestService _requestService;
        private readonly IBranchStockService _branchStockService;
        private readonly IApplicationSettingDetailService _applicationSettingDetailService;
        private readonly IItemService _itemService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly ILogService _logService;

        public StockInRequestController(IStockInHeaderService stockInHeaderService,
            IStockInDetailService stockInDetailService, ISupplierService supplierService,
            IPurchaseOrderHeaderService purchaseOrderHeaderService,
            IPurchaseOrderDetailsService purchaseOrderDetailsService, IRepository<StockInHeader> repository,
            IBranchService branchService, IRequestService requestService, IBranchStockService branchStockService,
            IItemService itemService, IApplicationSettingDetailService applicationSettingDetailService,
            IShipmentTypeService shipmentTypeService, ITransactionTypeService transactionTypeService,
            IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService, ITransferOrderHeaderService transferOrderHeaderService , ILogService logService)
        {
            _transferOrderHeaderService = transferOrderHeaderService;
            _logService = logService;
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _transactionTypeService = transactionTypeService;
            _shipmentTypeService = shipmentTypeService;
            _itemService = itemService;
            _applicationSettingDetailService = applicationSettingDetailService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _supplierService = supplierService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _repository = repository;
            _branchService = branchService;
            _requestService = requestService;
            _branchStockService = branchStockService;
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
            var data = DataSourceLoader.Load(GetStockInHeader(UserId).OrderByDescending(x => x.RequestId).ToList(), loadOptions);
            return Json(data);
        }

        public IActionResult Save(int RequestId, int PoId, bool IsPoOrder, bool IsTransferApprove)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");

            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            StockInRequestVm model = new StockInRequestVm();
            model.RequestId = RequestId;

            model.AppSettingValue = Convert.ToInt32(_applicationSettingDetailService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.FlagValue).FirstOrDefault());

            if (RequestId == 0 && PoId == 0)
            {
                model.StockInHeaderRequestVm = new StockInHeaderRequestVm();
                model.StockInDetailsRequestDto = new List<StockInDetailsRequestDto>();
                model.StockInHeaderRequestVm.Notes = null;
                model.StockInHeaderRequestVm.DocHeaderId = 0;
                model.StockInHeaderRequestVm.ActionType = "I";
                model.StockInHeaderRequestVm.ActionDate = DateTime.Now;
                model.StockInHeaderRequestVm.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                model.StockInHeaderRequestVm.Hide = false;
                model.StockInHeaderRequestVm.EntryDate = DateTime.Now;
                model.PurchaseOrderId = 0;
                model.TransferOrderId = 0;
                model.StockOutHeaderId = 0;
                model.TransactionTypeList = _transactionTypeService.GetAll().AsQueryable()
                 .Where(x => x.BaseId == 1).ToList();
                model.IsPoOrder = true;
                model.BranchList = _branchService.GetAll().AsQueryable().Where(x => x.BranchClassificationId != 2).ToList();
                model.BranchStockList = _branchStockService.GetAll().AsQueryable().Where(x => x.BaseId != 0).ToList();
                model.DirectSaveFlag = false;
                return View(model);
            }
            else if (RequestId > 0 && PoId == 0)
            {
                var header = _stockInHeaderService.GetRequestHeader(RequestId);
                model.SupplierId = header.SupplierId;
                model.SupplierName = header.SupplierName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate;
                model.Notes = header.Notes;
                model.BranchId = header.BranchId;
                model.PurchaseOrderId = header.PurchaseOrderId != null ? header.PurchaseOrderId : 0;
                model.BranchId = header.BranchId;
                model.BranchStockId = header.BranchStockId;
                model.StockOutHeaderId = header.StockOutHeaderId == null ? 0 : header.StockOutHeaderId;
                model.DirectSaveFlag = false;
                var stockInDetail = _stockInDetailService.GetStockInRequestDetails(RequestId);
                model.StockInDetailsRequestDto = stockInDetail;
                model.IsPoOrder = IsPoOrder;
                model.IsTransferApprove = IsTransferApprove;
                model.transferOrderDetails = stockInDetail.Select(x => new StockInTransferDetails
                {
                    InQuantity = x.QuantityReceived.GetValueOrDefault(),
                    ItemId = x.ItemId,
                    ItemName = x.ItemName,
                    ItemNameEng = x.ItemNameEng,
                    ConsumerPrice = x.ConsumerPrice,
                    Quantity = x.StockOutOrderQty,
                    Serial = x.Serial,
                    TransferOrderId = x.TransferOrderId,
                    StockOutHeaderId = x.StockOutHeaderId

                }).ToList();
                model.TransactionTypeList = _transactionTypeService.GetAll().ToList();
                model.TransactionTypeId = _transactionTypeService.GetAll().AsQueryable().Where(x => x.BaseId == header.TransactionTypeId).Select(x => x.BaseId).FirstOrDefault();
                model.TransferOrderId = header.TransferOrderId != null ? header.TransferOrderId : 0;
                return View(model);
            }

            else
            {
                model.DirectSaveFlag = true;
                model.IsPoOrder = true;
                model.EntryDate = DateTime.Now;
                model.DocDate = DateTime.Now;
                var SupplierData = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == PoId)
                                    join supplier in _supplierService.GetAll().AsQueryable() on po.SupplierId equals supplier.BaseId
                                    join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                    join shipment in _shipmentTypeService.GetAll().AsQueryable() on po.ShipmentTypeId equals shipment.BaseId
                                    select new
                                    {
                                        SupplierId = po.SupplierId,
                                        SupplierName = supplier.Name_Arab,
                                        BranchId = po.BranchId,
                                        BranchName = branch.Name_Arab,
                                        ShipmentTypeId = shipment.BaseId,
                                        ShipmentName = shipment.NameArab,
                                        ReceiptId = po.ReceiptId
                                    }).FirstOrDefault();
                model.SupplierId = SupplierData.SupplierId;
                model.SupplierName = SupplierData.SupplierName;
                model.BranchId = SupplierData.BranchId;
                model.BranchName = SupplierData.BranchName;
                model.ShipmentTypeId = SupplierData.ShipmentTypeId;
                model.ShipmentTypeName = SupplierData.ShipmentName;
                // model.RequestId = id;
                model.PurchaseOrderId = PoId;
                model.TransferOrderId = 0;
                model.StockOutHeaderId = 0;
                model.AppSettingValue = Convert.ToInt32(_applicationSettingDetailService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.FlagValue).FirstOrDefault());
                model.StockInHeaderRequestVm = new StockInHeaderRequestVm();
                model.StockInDetailsRequestDto = new List<StockInDetailsRequestDto>();
                model.StockInHeaderRequestVm.Notes = null;
                model.StockInHeaderRequestVm.DocHeaderId = 0;
                model.StockInHeaderRequestVm.ActionType = "I";
                model.StockInHeaderRequestVm.ActionDate = DateTime.Now;
                model.StockInHeaderRequestVm.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                model.StockInHeaderRequestVm.Hide = false;
                model.StockInHeaderRequestVm.EntryDate = DateTime.Now;
                model.StockInHeaderRequestVm.DocDate = DateTime.Now;
                model.TransactionTypeList = _transactionTypeService.GetAll().ToList();
                model.ReceiptId = SupplierData.ReceiptId;
                return View(model);

            }
        }

        [HttpPost]
        public IActionResult Save(StockInRequestVm StockInVm)
        {
            var branchId = StockInVm.TransactionTypeId == 1 ? _purchaseOrderHeaderService.GetAll().AsQueryable()
                .Where(x => x.BaseId == StockInVm.PurchaseOrderId).Select(s => s.BranchId).FirstOrDefault() : _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.TransferOrderId == StockInVm.TransferOrderId).Select(x => x.BranchId).FirstOrDefault();
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");

            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var VatValue = VatValueVm.VatValue();
            var result = new RequestResultVm();

            var modelList = new List<StockInDetailsRequestVm>();
            var serial = 1;

            if (StockInVm.TransactionTypeId == 1)
            {
                foreach (var item in StockInVm.StockInDetailsRequestVm)
                {
                    if (item.QuantityReceived <= 0 && item.BonusReceived <= 0)
                    {
                        return Json(new { success = false, message = "برجاء مراجعة الكميات",maintain=true });
                    }
                    else
                    {
                        var model = new StockInDetailsRequestVm();

                        var ItemVatBool = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.NoVat).FirstOrDefault();

                        model.Serial = serial;
                        model.ItemId = item.ItemId;
                        model.ItemPackageId = item.ItemPackageId;
                        model.QuantityReceived = item.QuantityReceived;
                        model.PurchaseOrderQuantity = item.PurchaseOrderQuantity;
                        model.RemarksArab = StockInVm.Notes;
                        model.Notes = StockInVm.Notes;
                        model.DocHeaderId = null;
                        model.ActionType = StockInVm.RequestId == 0 ? "I" : "U";
                        model.ActionDate = DateTime.Now;
                        model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                        model.Hide = false;
                        model.BonusComment = item.BonusComment;
                        model.BonusQuantity = item.BonusQuantity;
                        model.ExpireDate = item.ExpireDate;
                        model.BonusReceived = item.BonusReceived;
                        model.BonusExpireDate = item.ExpireDate;
                        model.BatchNumber = item.BatchNumber;
                        model.ConsumerPrice = item.ConsumerPrice;
                        model.Price = item.Price == 0 ? item.ConsumerPrice : item.Price;
                        model.AddedDiscountPercent = item.AddedDiscountPercent;
                        model.AddedDiscountValue = item.AddedDiscountValue;
                        model.DiscountPercent = item.DiscountPercent;
                        model.DiscountValue = item.DiscountValue;
                        model.NetValue = item.NetValue;
                        model.TotalValue = item.TotalValue;
                        model.VatValue = item.VatValue;
                        model.TotalPrice = item.TotalPrice;
                        serial++;
                        modelList.Add(model);
                    }
                }
            }
            else
            {
                foreach (var item in StockInVm.transferOrderDetails)
                {
                    var model = new StockInDetailsRequestVm();
                    var ItemVatBool = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).Select(x => x.NoVat).FirstOrDefault();
                    model.Serial = serial;
                    model.ItemId = item.ItemId;
                    model.QuantityReceived = item.InQuantity;
                    model.RemarksArab = StockInVm.Notes;
                    model.Notes = StockInVm.Notes;
                    model.DocHeaderId = null;
                    model.Price = item.ConsumerPrice;
                    model.BonusQuantity = 0;
                    model.BonusReceived = 0;
                    model.ActionType = StockInVm.RequestId == 0 ? "I" : "U";
                    model.ActionDate = DateTime.Now;
                    model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    model.Hide = false;
                    model.ConsumerPrice = item.ConsumerPrice;
                    model.TotalValue = item.TotalValue;
                    model.TotalPrice = item.TotalPrice;
                    model.DiscountPercent = item.DiscountPercent;
                    model.DiscountValue = item.DiscountValue;
                    model.NetValue = item.NetValue;
                    serial++;
                    modelList.Add(model);
                }

            }

            var StockInH = new StockInHeaderRequestVm()
            {
                PurchaseOrderId = StockInVm.TransactionTypeId == 11 ? (int?)null : StockInVm.PurchaseOrderId,
                SupplierId = StockInVm.SupplierId,
                EntryDate = DateTime.Now,
                DocDate = StockInVm.DocDate,
                IsDeleted = false,
                Notes = StockInVm.Notes,

                Hide = false,
                DocHeaderId = 0,
                BranchId = branchId,
                ActionDate = DateTime.Now,
                ActionType = StockInVm.RequestId == 0 ? "I" : "U",
                BranchStockId = StockInVm.BranchStockId,
                InvoiceIssued = false,
                UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";"),
                TotalValue = StockInVm.TotalValue,
                VatValue = StockInVm.VatValue,
                NetValue = StockInVm.NetValue,
                TotalAddedDiscount = StockInVm.TotalAddedDiscount,
                TotalDiscount = StockInVm.TotalDiscount,
                TotalPrice = StockInVm.TotalPrice,
                TransactionTypeId = StockInVm.TransactionTypeId,
                TransferOrderId = StockInVm.TransactionTypeId == 6 ? (int?)null : StockInVm.TransferOrderId,
                StockOutHeaderId = StockInVm.TransactionTypeId == 6 ? (int?)null : StockInVm.StockOutHeaderId
            };

            if (StockInVm.RequestId == 0)
            {
                var SubmittedOrNot = false;
                if (StockInVm.TransactionTypeId == 1)
                {
                    SubmittedOrNot = _stockInDetailService.IsStockInReceivedCompleted(StockInVm.PurchaseOrderId, modelList, UserId);
                }
                if (SubmittedOrNot == true || StockInVm.TransactionTypeId == 11)
                {
                    try
                    {
                        result = _requestService.Request_AddRequestStockIn(2, null, UserName, UserId, IPAddress, StockInH.ObjectToDataTable(), modelList.ListToDataTable());
                        result.STATUS = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                        return Json(new { success = result.STATUS, message = "لم تتم عملية التسجيل بنجاح برجاء مراجعة الكميات " });
                    }
                    //Logs
                    var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                    _logService.AddLog(LogData.StockInHeadersRequest, null, SerializeObject(StockInH), requestId);
                    _logService.AddLog(LogData.StockInDetailsRequest, null, SerializeObject(modelList), requestId);

                }
                else
                {
                    result.STATUS = false;
                    return Json(new { success = result.STATUS, message = "لم تتم عملية التسجيل بنجاح برجاء مراجعة الكميات " });
                }
            }
            else
            {
                result = _requestService.Request_AddRequestStockIn(2, StockInVm.RequestId, UserName, UserId, IPAddress, StockInH.ObjectToDataTable(), modelList.ListToDataTable());
                result.STATUS = true;

                //Logs
                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == StockInVm.RequestId && x.RequestDefId == RequestData.StockInHeaderRequestDef).Select(s=>s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == StockInVm.RequestId && x.RequestDefId == RequestData.StockInDetailRequestDef).Select(s=>s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.StockInHeadersRequest, oldHeader, SerializeObject(StockInH), StockInVm.RequestId);
                _logService.AddLog(LogData.StockInDetailsRequest, oldDetail, SerializeObject(modelList), StockInVm.RequestId);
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
                return Json(new { success = false, message = "عفواً أمر الاستلام مربوط عليه بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }
        public IActionResult ReadPo(DataSourceLoadOptions loadOptions, int supplierId)
        {
            // StatusId = 1 -- الكمية لم يتم استلامها أو ارتجاعها كاملة
            var myData = _purchaseOrderHeaderService.GetAllOrder().Where(x => x.SupplierId == supplierId && x.StatusId == 1).ToList();
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult ReadPoForIndex(DataSourceLoadOptions loadOptions)
        {
            // StatusId = 1 -- الكمية لم يتم استلامها أو ارتجاعها كاملة
            var myData = _purchaseOrderHeaderService.GetAllOrder().AsQueryable().Where(x => x.StatusId == 1);
            var data = DataSourceLoader.Load(myData, loadOptions);
            return Json(data);
        }

        public IActionResult ReadPoDetail(DataSourceLoadOptions loadOptions, int purchaseOrderId, int RequestId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (RequestId == 0)
            {
                var myData = _stockInDetailService.GetPoDetailForStockIns(purchaseOrderId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
            else
            {
                var myData = _stockInDetailService.GetPoDetailForEditStockIn(purchaseOrderId, RequestId, userId);
                var data = DataSourceLoader.Load(myData, loadOptions);
                return Json(data);

            }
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

        public bool GetUserFlag(int PinCode, int serial, int flag)
        {

            var Result = Helpers.Helpers.CheckUserFlag(PinCode, serial, flag);
            return Result;
        }

        public bool AddExpiredRow()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var Result = Helpers.Helpers.AddExpiredRow(userId,1);
            return Result;
        }

        public IQueryable<StockInResultVm> GetStockInHeader(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(2, UserId);
            var stockIn = (from stockindata in dataTable.ToCollection<StockInResultVm>().AsQueryable().Where(x => x.TransactionTypeId == 1)
                           join supplier in _supplierService.GetAll().AsQueryable() on stockindata.SupplierId equals supplier.BaseId into res
                           from result in res.DefaultIfEmpty()
                           join branch in _branchService.GetAll().AsQueryable() on stockindata.BranchId equals branch.BaseId
                           join transactionType in _transactionTypeService.GetAll().AsQueryable() on stockindata.TransactionTypeId equals transactionType.BaseId
                           join transferHeader in _transferOrderHeaderService.GetAll().AsQueryable() on stockindata.TransferOrderId equals transferHeader.BaseId into res2
                           from result2 in res2.DefaultIfEmpty()
                           select new StockInResultVm()
                           {
                               BaseId = result != null ? stockindata.PurchaseOrderId : 0,
                               SupplierId = result != null ? result.BaseId : 0,
                               SupplierName = result != null ? result.Name_Arab : "غير متوفر",
                               DocDate = stockindata.DocDate,
                               EntryDate = stockindata.EntryDate,
                               PurchaseOrderId = result != null ? stockindata.PurchaseOrderId : 0,
                               IsDeleted = stockindata.IsDeleted,
                               Notes = stockindata.Notes,
                               RequestDefId = stockindata.RequestDefId,
                               RequestId = stockindata.RequestId,
                               Status = stockindata.Status,
                               Step = stockindata.Step,
                               StepName = stockindata.StepName,
                               StatusName = stockindata.StatusName,
                               BranchName = branch.Name_Arab,
                               TransferOrderId = result == null ? stockindata.TransferOrderId : 0,
                               TransactionTypeName = transactionType.NameArab,
                               IsPoOrder = stockindata.TransactionTypeId == 1 ? true : false,
                               TransferReceiptId = result2 == null ? (int?)null : result2.ReceiptId

                           }).AsQueryable();
            return stockIn;
        }


    }
}