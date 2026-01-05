using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Service.Extensions;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;


namespace HubStore.Controllers
{
    [Authorize]
    public class DirectPurchaseOrderRequestController : Controller
    {
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IItemService _itemService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IPackageService _packageService;
        private readonly IMapper _mapper;
        private readonly ISupplierItemPriceService _supplierItemPriceService;
        private readonly IOtherService _otherService;
        private readonly IDataTempService _dataTempService;
        private readonly ILogService _logService;


        public DirectPurchaseOrderRequestController(IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IMapper mapper, ISupplierItemPriceService supplierItemPriceService, IOtherService otherService, IDataTempService dataTempService , ILogService logService)
        {
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _requestService = requestService;
            _supplierService = supplierService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _itemService = itemService;
            _systemUtilityService = systemUtilityService;
            _packageService = packageService;
            _mapper = mapper;
            _supplierItemPriceService = supplierItemPriceService;
            _otherService = otherService;
            _dataTempService = dataTempService;
            _logService = logService;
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
            var data = DataSourceLoader.Load(_purchaseOrderHeaderService.GetPurchaseOrderRequestList(UserId).Where(x => x.BranchClassificationId == 2).OrderByDescending(x => x.RequestId), loadOptions);
            return Json(data);
        }

        public IActionResult ReadFilterDx(DataSourceLoadOptions loadOptions, int supplierId, DateTime priceDate, DateTime PoDocDate)
        {
            if (loadOptions.Filter != null)
            {
                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                    {
                        if (loadOptions.Filter[0].ToString() == "ItemName")
                        {
                            var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                            var dataFromDb = _supplierItemPriceService.GetSupplierItemForPurchaseOrder(supplierId, priceDate, PoDocDate)
                                .AsQueryable();
                            var items = dataFromDb.Where(item => EF.Functions.Like(item.ItemName, newTerm));
                            //var dataWildCard =  DataSourceLoader.Load(items, loadOptions);
                            return Json(items);
                        }
                    }
                }
            }
            if (loadOptions.Filter != null)
            {
                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                    {
                        if (loadOptions.Filter[0].ToString() == "ItemNameEng")
                        {
                            var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                            var dataFromDb = _supplierItemPriceService.GetSupplierItemForPurchaseOrder(supplierId, priceDate, PoDocDate)
                                .AsQueryable();
                            var items = dataFromDb.Where(item => EF.Functions.Like(item.ItemNameEng, newTerm));
                            //var dataWildCard =  DataSourceLoader.Load(items, loadOptions);
                            return Json(items);
                        }
                    }
                }
            }

            var data = DataSourceLoader.Load(_supplierItemPriceService.GetSupplierItemForPurchaseOrder(supplierId, priceDate, PoDocDate).AsQueryable(), loadOptions);
            return Json(data);
        }


        public IActionResult Save(int id, int fromTemp, int doDelete, int withoutCommits)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            PurchaseOrderRequestVM model = new PurchaseOrderRequestVM();
            model.BranchList = _branchService.GetAll().AsQueryable().ToList();
            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
            model.RequestId = id;
            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
            model.WithoutCommits = withoutCommits;

            if (withoutCommits == 0)
            {
                if (fromTemp == 1)
                {
                    if (doDelete == 1)
                    {
                        _dataTempService.ClearTempData(TransactionTypeData.DirectPurchaseOrder, userId);

                        model.PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequest();
                        model.PurchaseOrderHeaderRequest.DocDate = DateTime.Today;
                        model.PurchaseOrderHeaderRequest.Notes = null;
                        model.PurchaseOrderHeaderRequest.DocHeaderId = null;
                        model.PurchaseOrderHeaderRequest.ActionType = "I";
                        model.PurchaseOrderHeaderRequest.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                        model.PurchaseOrderHeaderRequest.Hide = false;
                        model.PurchaseOrderHeaderRequest.EntryDate = DateTime.Now;
                        model.PurchaseOrderHeaderRequest.VatPercent = Convert.ToDecimal(_systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.UtilityValue).FirstOrDefault());
                        model.BranchList = _branchService.GetAll().AsQueryable().ToList();
                        return View(model);
                    }
                    else
                    {
                        var formsTemp = _dataTempService.GetTemp(TransactionTypeData.DirectPurchaseOrder, userId);

                        var header = JsonConvert.DeserializeObject<PurchaseOrderHeaderRequest>(formsTemp?.Header);
                        header.supplierName = _supplierService.GetAll().AsQueryable()
                            .Where(x => x.BaseId == header.SupplierId).Select(s => s.Name_Arab).FirstOrDefault();
                        model.PurchaseOrderHeaderRequest = header;
                        model.PurchaseOrderHeaderRequest.EntryDate = DateTime.Now;

                        var detailDb = new List<PurchaseOrderDetailRequest>();
                        if (formsTemp != null)
                            foreach (var item in formsTemp.DetailList)
                            {
                                var dataModel =
                                    JsonConvert.DeserializeObject<PurchaseOrderDetailRequest>(item.TempContent);
                                dataModel.TempOrder = item.TempOrder;
                                detailDb.Add(dataModel);
                            }
                        model.TempOrder = _dataTempService.GetLastTempOrder(TransactionTypeData.DirectPurchaseOrder, userId);

                        var itemIds = detailDb.Select(x => x.ItemId).ToList();
                        //var packageIds = detailDb.Select(x => x.PackageId).ToList(); ----------->>> fuck area
                        var items = _itemService.GetAll().AsQueryable().Where(x => itemIds.Contains(x.BaseId)).ToList();
                        //var packages = _packageService.GetAll().AsQueryable().Where(x => packageIds.Contains(x.BaseId)).ToList(); ----------->>> fuck area

                        var details = from detail in detailDb
                                      join item in items on detail.ItemId equals item.BaseId
                                      //join package in packages on detail.PackageId equals package.BaseId into packageList ----------->>> fuck area
                                      //from package in packageList.DefaultIfEmpty() ----------->>> fuck area
                                      select new PurchaseOrderDetailRequest()
                                      {
                                          ItemId = detail.ItemId,
                                          //PackageId = detail.PackageId, ----------->>> fuck area
                                          ItemName = item.NameArab,
                                          ItemNameEng = item.NameEng,
                                          AddedDiscountPercent = detail.AddedDiscountPercent,
                                          InQuantity = detail.InQuantity,
                                          InQuantityBonus = detail.InQuantityBonus,
                                          VatValue = detail.VatValue,
                                          ValueAfterTaxes = detail.ValueAfterTaxes,
                                          ValueAfterDeduction = detail.ValueAfterDeduction,
                                          TotalValue = detail.TotalValue,
                                          TotalPrice = detail.TotalPrice,
                                          Serial = detail.Serial,
                                          RemarksArab = detail.RemarksArab,
                                          Quantity = detail.Quantity,
                                          BonusQuantity = detail.BonusQuantity,
                                          AddedDiscountValue = detail.AddedDiscountValue,
                                          MainDiscountPercent = detail.MainDiscountPercent,
                                          NetValue = detail.NetValue,
                                          MainDiscountValue = detail.MainDiscountValue
                                          ,
                                          Notes = detail.Notes,
                                          //PackageName = package.NameArab, ----------->>> fuck area
                                          Price = detail.Price,
                                          RemarksEng = detail.RemarksEng,
                                          TempOrder = detail.TempOrder
                                      };

                        model.PurchaseOrderDetailRequests = details.ToList();
                        return View(model);
                    }
                }
                else
                {
                    if (id == 0)
                    {
                        model.PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequest();
                        model.PurchaseOrderHeaderRequest.DocDate = DateTime.Today;
                        model.PurchaseOrderHeaderRequest.Notes = null;
                        model.PurchaseOrderHeaderRequest.DocHeaderId = null;
                        model.PurchaseOrderHeaderRequest.ActionType = "I";
                        model.PurchaseOrderHeaderRequest.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                        model.PurchaseOrderHeaderRequest.Hide = false;
                        model.PurchaseOrderHeaderRequest.EntryDate = DateTime.Now;
                        model.PurchaseOrderHeaderRequest.VatPercent = Convert.ToDecimal(_systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.UtilityValue).FirstOrDefault());
                        model.BranchList = _branchService.GetAll().AsQueryable().ToList();
                        return View(model);
                    }
                    else
                    {
                        model.PurchaseOrderHeaderRequest = _purchaseOrderHeaderService.GetRequestHeader(id);
                        model.PurchaseOrderHeaderRequest.Notes = null;
                        model.PurchaseOrderHeaderRequest.DocHeaderId = null;
                        model.PurchaseOrderHeaderRequest.ActionType = "U";
                        model.PurchaseOrderHeaderRequest.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                        model.PurchaseOrderHeaderRequest.Hide = false;
                        model.PurchaseOrderDetailRequests = _purchaseOrderDetailsService.GetRequestDetails(id);
                        return View(model);
                    }
                }
            }
            else
            {
                model.PurchaseOrderHeaderRequest = _purchaseOrderHeaderService.GetPurchaseOrderHeader(id);
                model.PurchaseOrderDetailRequests = _purchaseOrderDetailsService.GetPurchaseOrderDetails(id);
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Save(PurchaseOrderRequestReaultVM model)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();

            var VatValue = VatValueVm.VatValue();

            var DetailsList = new List<PurchaseOrderDetailRequestReault>();
            foreach (var detail in model.PurchaseOrderDetailRequests)
            {
                var Detailmodel = new PurchaseOrderDetailRequestReault();

                Detailmodel.Serial = detail.Serial;
                Detailmodel.ItemId = detail.ItemId;
                Detailmodel.Quantity = detail.Quantity;
                Detailmodel.ItemPackageId = detail.ItemPackageId;
                Detailmodel.Price = detail.Price;
                Detailmodel.TotalValue = detail.TotalValue;
                Detailmodel.Notes = detail.Notes;
                Detailmodel.DocHeaderId = detail.DocHeaderId;
                Detailmodel.ActionType = detail.ActionType;
                Detailmodel.ActionDate = DateTime.Now;
                Detailmodel.UserDesc = detail.UserDesc;
                Detailmodel.Hide = detail.Hide;
                Detailmodel.AddedDiscountPercent = detail.AddedDiscountPercent;
                Detailmodel.MainDiscountPercent = detail.MainDiscountPercent;
                Detailmodel.MainDiscountValue = detail.MainDiscountValue;
                Detailmodel.AddedDiscountValue = detail.AddedDiscountValue;
                Detailmodel.BonusQuantity = detail.BonusQuantity;
                Detailmodel.InQuantity = detail.InQuantity;
                Detailmodel.RemarksArab = detail.RemarksArab;
                Detailmodel.RemarksEng = detail.RemarksEng;
                Detailmodel.TotalPrice = detail.TotalPrice;
                Detailmodel.VatValue = detail.VatValue;
                Detailmodel.NetValue = detail.NetValue;
                Detailmodel.InQuantityBonus = detail.InQuantityBonus;

                if (((detail.NetValue <= 0 || detail.NetValue == null || detail.TotalValue <= 0 || detail.TotalPrice <= 0) && detail.Quantity > 0))
                {
                    return Json(new { success = false, message = "عفواً يوجد أصناف بقيم صفر برجاء المراجعة" });
                }
                DetailsList.Add(Detailmodel);
            }


            //PO Header instead of filling it in the Procedure
            var Header = new PurchaseOrderHeaderRequestReault();
            Header.DocDate = model.PurchaseOrderHeaderRequest.DocDate;
            Header.EntryDate = DateTime.Now;
            Header.SupplierId = model.PurchaseOrderHeaderRequest.SupplierId;
            Header.InvoiceId = model.PurchaseOrderHeaderRequest.InvoiceId;
            Header.StatusId = model.PurchaseOrderHeaderRequest.StatusId;
            Header.TotalValue = model.PurchaseOrderHeaderRequest.TotalValue;
            Header.VatValue = model.PurchaseOrderHeaderRequest.VatValue;
            Header.CreditPayment = model.PurchaseOrderHeaderRequest.CreditPayment;
            Header.DueDate = model.PurchaseOrderHeaderRequest.DueDate;
            Header.PaymentPeriodDays = model.PurchaseOrderHeaderRequest.PaymentPeriodDays;
            Header.BranchId = model.PurchaseOrderHeaderRequest.BranchId;
            Header.ShipmentTypeId = model.PurchaseOrderHeaderRequest.ShipmentTypeId;
            Header.DeliveryDate = model.PurchaseOrderHeaderRequest.DeliveryDate;
            Header.CustomerId = model.PurchaseOrderHeaderRequest.CustomerId;
            Header.Notes = model.PurchaseOrderHeaderRequest.Notes;
            Header.DocHeaderId = model.PurchaseOrderHeaderRequest.DocHeaderId;
            Header.ActionType = model.PurchaseOrderHeaderRequest.ActionType;
            Header.ActionDate = DateTime.Now;
            Header.UserDesc = model.PurchaseOrderHeaderRequest.UserDesc;
            Header.Hide = model.PurchaseOrderHeaderRequest.Hide;
            Header.Closed = model.PurchaseOrderHeaderRequest.Closed;
            Header.RemarksArab = model.PurchaseOrderHeaderRequest.RemarksArab;
            Header.RemarksEng = model.PurchaseOrderHeaderRequest.RemarksEng;
            Header.VatPercent = model.PurchaseOrderHeaderRequest.VatPercent;
            Header.BranchStockId = model.PurchaseOrderHeaderRequest.BranchStockId;
            Header.Reference = model.PurchaseOrderHeaderRequest.Reference;
            Header.NetValue = model.PurchaseOrderHeaderRequest.NetValue;
            Header.TotalAddedDiscount = model.PurchaseOrderHeaderRequest.TotalAddedDiscount;
            Header.TotalDiscount = model.PurchaseOrderHeaderRequest.TotalDiscount;
            Header.TotalPrice = model.PurchaseOrderHeaderRequest.TotalPrice;
            if ((Header.NetValue <= 0  || Header.TotalValue <= 0 || Header.TotalPrice <= 0) && DetailsList.Select(x => x.Quantity).Sum() > 0)
            {
                return Json(new { success = false, message = "عفواً يوجد أصناف بقيم صفر برجاء المراجعة" });
            }

            if (model.RequestId == 0)
            {
                result = _requestService.Request_AddRequest(1, UserName, UserId, IPAddress, Header.ObjectToDataTable(), DetailsList.ListToDataTable());
                result.STATUS = true;
                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.DirectPurchaseOrderHeadersRequest, null, SerializeObject(Header), requestId);
                _logService.AddLog(LogData.DirectPurchaseOrderDetailsRequest, null, SerializeObject(DetailsList), requestId);
            }
            else
            {
                result = _requestService.Request_EditRequest(1, model.RequestId, UserName, UserId, IPAddress, Header.ObjectToDataTable(), DetailsList.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.PurchaseOrderHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.PurchaseOrderDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.DirectPurchaseOrderHeadersRequest, oldHeader, SerializeObject(Header), model.RequestId);
                _logService.AddLog(LogData.DirectPurchaseOrderDetailsRequest, oldDetail, SerializeObject(DetailsList), model.RequestId);
            }
            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }



        [HttpPost]
        public IActionResult SendTemp(DataTempSend data)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            _dataTempService.PostTemp(TransactionTypeData.DirectPurchaseOrder, userId, data.Header, data.Detail, data.TempOrder, data.IsUpdate, userName, iPAddress);
            return Ok();
        }

        [HttpPost]
        public IActionResult RemoveTemp(int tempOrder, int RequestId)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (RequestId == 0)
                _dataTempService.DeleteTemp(TransactionTypeData.DirectPurchaseOrder, userId, tempOrder);

            return Ok();
        }

        [HttpPost]
        public IActionResult ClearTempData()
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.ClearTempData(TransactionTypeData.DirectPurchaseOrder, userId);
            return Ok();
        }

        public IActionResult CheckIfTempExist()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var count = _dataTempService.GetTempCount(TransactionTypeData.DirectPurchaseOrder, userId);
            var result = count > 0;

            return Json(new { exist = result });
        }


        //[HttpPost]
        //public IActionResult SendTemp(PurchaseOrderRequestReaultVM model)
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    var userName = HttpContext.Session.GetString("UserName");
        //    var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
        //    var detailCount = 0;

        //    var header = JsonConvert.SerializeObject(model.PurchaseOrderHeaderRequest);
        //    var detail = JsonConvert.SerializeObject(model.PurchaseOrderDetailRequests);

        //    if (detail != "null")
        //        detailCount = Convert.ToInt32(JsonConvert.SerializeObject(model.PurchaseOrderDetailRequests.Count));


        //    _formsTempService.PostTemp(TransactionTypeData.DirectPurchaseOrder, userId, header, detail, detailCount, userName, iPAddress);

        //    return Ok();
        //}

        //[HttpPost]
        //public IActionResult RemoveTemp()
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    _formsTempService.RemoveTemp(TransactionTypeData.DirectPurchaseOrder, userId);
        //    return Ok();
        //}

        //public IActionResult CheckIfTempExist()
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    var count = _formsTempService.GetTempCount(TransactionTypeData.DirectPurchaseOrder, userId);
        //    var result = count > 0;

        //    return Json(new { exist = result });
        //}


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
                return Json(new { success = false, message = "طلب الشراء مربوط عليه بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }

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
    }
}