using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Helpers;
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
    public class PurchaseOrderRequestController : Controller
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
        private readonly ISectionTypeService _sectionTypeService;
        private readonly ILogService _logService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBranchClassificationService _branchClassificationService;
        private readonly IItemPackageService _itemPackageService;

        public PurchaseOrderRequestController(IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IMapper mapper, ISupplierItemPriceService supplierItemPriceService, IOtherService otherService, IDataTempService dataTempService, ISectionTypeService sectionTypeService, ILogService logService, IHttpContextAccessor httpContextAccessor, IBranchClassificationService branchClassificationService , IItemPackageService itemPackageService)
        {
            _itemPackageService = itemPackageService;
            _sectionTypeService = sectionTypeService;
            _logService = logService;
            _httpContextAccessor = httpContextAccessor;
            _branchClassificationService = branchClassificationService;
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
            var data = DataSourceLoader.Load(_purchaseOrderHeaderService.GetPurchaseOrderRequestList(UserId).Where(x => x.BranchClassificationId != 2).OrderByDescending(x => x.RequestId), loadOptions);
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
            //model.BranchList = _branchService.GetAll().AsQueryable().Where(x => _httpContextAccessor.GetUserBranches().Contains(x.BaseId)).ToList(); // till identity is availble
            model.BranchList = _branchService.GetAll().AsQueryable().ToList(); // till identity is availble
            //model.BranchList = _branchService.GetAll().ToList();
            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
            model.RequestId = id;
            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
            model.WithoutCommits = withoutCommits;


            model.SectionTypes = _sectionTypeService.GetAll().ToList();
            model.SectionTypes.Insert(0, new SectionType
            {
                BaseId = 0,
                NameArab = "غير محدد"
            });



            if (withoutCommits == 0)
            {
                if (fromTemp == 1)
                {
                    if (doDelete == 1)
                    {
                        _dataTempService.ClearTempData(TransactionTypeData.PurchaseOrder, userId);

                        model.PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequest();
                        model.PurchaseOrderHeaderRequest.DocDate = DateTime.Today;
                        model.PurchaseOrderHeaderRequest.Notes = null;
                        model.PurchaseOrderHeaderRequest.DocHeaderId = null;
                        model.PurchaseOrderHeaderRequest.ActionType = "I";
                        model.PurchaseOrderHeaderRequest.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                        model.PurchaseOrderHeaderRequest.Hide = false;
                        model.PurchaseOrderHeaderRequest.EntryDate = DateTime.Now;
                        model.PurchaseOrderHeaderRequest.VatPercent = Convert.ToDecimal(_systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.UtilityValue).FirstOrDefault());
                        return View(model);
                    }
                    else
                    {
                        var formsTemp = _dataTempService.GetTemp(TransactionTypeData.PurchaseOrder, userId);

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
                        model.TempOrder = _dataTempService.GetLastTempOrder(TransactionTypeData.PurchaseOrder, userId);

                        var itemIds = detailDb.Select(x => x.ItemId).ToList();
                        //var itemPackageIds = detailDb.Select(x => x.ItemPackageId).ToList(); //------------->>> fuck area
                        var items = _itemService.GetAll().AsQueryable().Where(x => itemIds.Contains(x.BaseId)).ToList();
                        //var packages = _packageService.GetAll().AsQueryable().Where(x => packageIds.Contains(x.BaseId)).ToList(); //------------->>> fuck area

                        var details = from detail in detailDb
                                      join item in items on detail.ItemId equals item.BaseId
                                      join itemPackages in _itemPackageService.GetAll().AsQueryable() on detail.ItemPackageId equals itemPackages.BaseId
                                      join pack in _packageService.GetAll().AsQueryable() on itemPackages.PackageId equals pack.BaseId
                                      //join package in packages on detail.PackageId equals package.BaseId into packageList ------------->>> fuck area
                                      //from package in packageList.DefaultIfEmpty() ------------->>> fuck area
                                      select new PurchaseOrderDetailRequest()
                                      {
                                          ItemId = detail.ItemId,
                                          ItemPackageId = detail.ItemPackageId, //------------->>> fuck area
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
                                          PackageName = pack.NameArab, //------------->>> fuck area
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
            // var UserId = HttpContext.Session.GetString("UserId");
            // var UserName = HttpContext.Session.GetString("UserName");
            var result = new RequestResultVm();
            try
            {
                var UserId = HttpContext.Session.GetString("UserId");
                var UserName = HttpContext.Session.GetString("UserName");
                var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                var VatValue = VatValueVm.VatValue();

                var DetailsList = new List<PurchaseOrderDetailRequestReault>();

                foreach (var detail in model.PurchaseOrderDetailRequests)
                {
                    var Detailmodel = new PurchaseOrderDetailRequestReault();

                    Detailmodel.Serial = detail.Serial;
                    Detailmodel.ItemId = detail.ItemId;
                    Detailmodel.Quantity = detail.Quantity;
                    Detailmodel.ItemPackageId = detail.ItemPackageId; //------------->>> fuck area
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

                    if ((detail.NetValue <= 0 || detail.NetValue == null || detail.TotalValue <= 0 || detail.TotalPrice <= 0) && detail.Quantity > 0)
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
                Header.SupplierDelegate = model.PurchaseOrderHeaderRequest.SupplierDelegate;
                if ((Header.NetValue <= 0 || Header.TotalValue <= 0 || Header.TotalPrice <= 0) && DetailsList.Select(x => x.Quantity).Sum() > 0)
                {
                    return Json(new { success = false, message = "عفواً يوجد أصناف بقيم صفر برجاء المراجعة" });
                }

                //UpdateItemsSections(model); // for Updating Items Sections

                if (model.RequestId == 0)
                {
                    result = _requestService.Request_AddRequest(1, UserName, UserId, IPAddress, Header.ObjectToDataTable(), DetailsList.ListToDataTable());
                    result.STATUS = true;
                    var requests = _requestService.GetAll().AsQueryable();
                    var requestId = 0;
                    if (requests.Count() != 0)
                        requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                    _logService.AddLog(LogData.PurchaseOrderHeadersRequest, null, SerializeObject(Header), requestId);
                    _logService.AddLog(LogData.PurchaseOrderDetailsRequest, null, SerializeObject(DetailsList), requestId);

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

                    _logService.AddLog(LogData.PurchaseOrderHeadersRequest, oldHeader, SerializeObject(Header), model.RequestId);
                    _logService.AddLog(LogData.PurchaseOrderDetailsRequest, oldDetail, SerializeObject(DetailsList), model.RequestId);
                }
                _itemService.UpdateIsDeficient(model.PurchaseOrderDetailRequests.ToList()); //UpdateIsDeficientInItems
            }

            catch (Exception e)
            {
                Console.WriteLine(e);
                
            }

            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }


        public void UpdateItemsSections(PurchaseOrderRequestReaultVM model)
        {
            var successModel = new SuccessMessageDto();
            if (model.SectionTypeId > 0)
            {
                if (model.SectionTypeId == 1)
                {
                    foreach (var item in model.PurchaseOrderDetailRequests)
                    {
                        var itemInDb = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).FirstOrDefault();
                        if (itemInDb != null)
                        {
                            if (itemInDb.SectionId == 5)
                            {
                                continue;
                            }
                            else
                            {
                                itemInDb.SectionId = 5;
                                _itemService.Update(itemInDb);

                            }
                        }

                    }
                }
                else if (model.SectionTypeId == 2)
                {
                    foreach (var item in model.PurchaseOrderDetailRequests)
                    {
                        var itemInDb = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).FirstOrDefault();
                        if (itemInDb != null)
                        {
                            if (itemInDb.SectionId == 2)
                            {
                                continue;
                            }
                            else
                            {
                                itemInDb.SectionId = 2;
                                _itemService.Update(itemInDb);
                            }
                        }
                    }
                }
                else if (model.SectionTypeId == 3)
                {
                    foreach (var item in model.PurchaseOrderDetailRequests)
                    {
                        var itemInDb = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == item.ItemId).FirstOrDefault();
                        if (itemInDb != null)
                        {
                            if (itemInDb.SectionId == 7)
                            {
                                continue;
                            }
                            else
                            {
                                itemInDb.SectionId = 7;
                                _itemService.Update(itemInDb);
                            }
                        }
                    }
                }
            }

        }

        public JsonResult GetSupplierDelegate(int SupplierId)
        {
            var supplierDelegate = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == SupplierId).Select(x => x.CompanyPerson).FirstOrDefault();
            return Json(supplierDelegate);
        }


        [HttpPost]
        public IActionResult SendTemp(DataTempSend data)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            _dataTempService.PostTemp(TransactionTypeData.PurchaseOrder, userId, data.Header, data.Detail, data.TempOrder, data.IsUpdate, userName, iPAddress);
            return Ok();
        }

        [HttpPost]
        public IActionResult RemoveTemp(int tempOrder, int RequestId)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (RequestId == 0)
                _dataTempService.DeleteTemp(TransactionTypeData.PurchaseOrder, userId, tempOrder);

            return Ok();
        }

        [HttpPost]
        public IActionResult ClearTempData()
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.ClearTempData(TransactionTypeData.PurchaseOrder, userId);
            return Ok();
        }

        public IActionResult CheckIfTempExist()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var count = _dataTempService.GetTempCount(TransactionTypeData.PurchaseOrder, userId);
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


        //    _formsTempService.PostTemp(TransactionTypeData.PurchaseOrder, userId, header, detail, detailCount, userName, iPAddress);

        //    return Ok();
        //}

        //[HttpPost]
        //public IActionResult RemoveTemp()
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    _formsTempService.RemoveTemp(TransactionTypeData.PurchaseOrder, userId);
        //    return Ok();
        //}

        //public IActionResult CheckIfTempExist()
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    var count = _formsTempService.GetTempCount(TransactionTypeData.PurchaseOrder, userId);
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
                .Select(x => x.Target).FirstOrDefault() ?? 0;
            var myPurchases = _otherService.GetSupplierTarget(supplierId) ?? 0;

            var supplierTargetRest = supplierTarget - myPurchases;

            var data = new SupplierTargetVm()
            {
                MyPurchases = myPurchases,
                SupplierTarget = supplierTarget,
                SupplierTargetRest = supplierTargetRest
            };
            return Json(data);
        }

        public IActionResult IsBranchSafe(int branchId)
        {
            var isSafe = false;
            var branch = _branchService.GetID(branchId)?.BranchClassificationId;
            if (branch != null)
            {
                isSafe = _branchClassificationService.GetID(branch.GetValueOrDefault()).BaseId == 2;
            }
            return Json(isSafe);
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

        public JsonResult GetItemDetails(int supplierId, DateTime priceDate, DateTime PoDocDate , int itemId)
        {
            var result = _supplierItemPriceService.GetSupplierPurchaseOrderForItem(supplierId, priceDate, PoDocDate , itemId).ToList();

            return Json(result);
        }
    }
}