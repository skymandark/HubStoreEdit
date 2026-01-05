using System;
using System.Collections.Generic;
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
    public class StockInReturnRequestController : Controller
    {
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IReturnReasonService _returnReasonService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ILogService _logService;

        public StockInReturnRequestController(IStockInReturnHeaderService stockInReturnHeaderService , IStockInReturnDetailService stockInReturnDetailService , IRequestService requestService , ISupplierService supplierService , IBranchService branchService , IPurchaseOrderHeaderService purchaseOrderHeaderService , IReturnReasonService returnReasonService,ISupplierClaimHeaderService  supplierClaimHeaderService , ILogService logService)
        {
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _logService = logService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _requestService = requestService;
            _supplierService = supplierService;
            _branchService = branchService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _returnReasonService = returnReasonService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            //return View(userCanDo);
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_stockInReturnHeaderService.GetStockInReturnRequestList(userId).OrderByDescending(x => x.RequestId), loadOptions);
            return Json(data);
        }

        public IActionResult ReadPo(DataSourceLoadOptions loadOptions, int supplierId)
        {
            var data = DataSourceLoader.Load(_purchaseOrderHeaderService.GetAllOrderFoSupplierId(supplierId), loadOptions);
            return Json(data);
        }

        public IActionResult ReadSoDetail(DataSourceLoadOptions loadOptions, int supplierId , int purchaseOrderId)
        {
            var data = DataSourceLoader.Load(_stockInReturnDetailService.GetSiDetailForReturn(supplierId, purchaseOrderId), loadOptions);
            return Json(data);
        }

        public IActionResult Save(int id,int IsDimmed)
        {
            var returnReasons = _returnReasonService.GetAll().AsQueryable().ToList();
            var model = new StockInReturnVm();

            model.RequestId = id;
            model.BranchStockId = 1;
            //model.BranchList = _branchService.GetAll().AsQueryable().Where(x => x.BranchClassificationId != 2).ToList();
            model.BranchList = _branchService.GetAll().AsQueryable().ToList();
            model.ReturnReasonsList = returnReasons;
            model.ReturnReason = new ReturnReason();
            if (id == 0 && IsDimmed == 0)
            {
                model.DocDate = DateTime.Today;
                model.BranchStockId = 0;
                return View(model);
            }
            else if (id > 0 && IsDimmed == 0)
            {
                var header = _stockInReturnHeaderService.GetRequestHeader(id);
                var detail = _stockInReturnDetailService.GetSiDetailForEditReturn(id);

                model.SupplierId = header.SupplierId;
                model.SupplierName = header.SupplierName;
                model.EntryDate = header.EntryDate;
                model.DocDate = header.DocDate;
                model.Remarks = header.Remarks;
                model.Reference = header.Reference;
                model.StockInReturnList = detail;
                model.BranchId = header.BranchId;
                model.BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId).Select(s => s.Name_Arab).FirstOrDefault();
                model.BranchStockId = header.BranchStockId;
                model.TotalValue = header.TotalValue;
                model.ReturnReasonId = header.ReturnReasonId;
                model.ReturnReason = returnReasons.FirstOrDefault(x => x.BaseId == header.ReturnReasonId);
                model.TotalAddedDiscount = header.TotalAddedDiscount;
                model.TotalDiscount = header.TotalDiscount;
                model.TotalPrice = header.TotalPrice;
                model.TotalValue = header.TotalValue;
                model.VatValue = header.VatValue;
                model.NetValue = header.NetValue;
                return View(model);
            }

            else if (id > 0 && IsDimmed == 1)
            {
                var Data = _supplierClaimHeaderService.GetDimmedData(id, 2);

                model.BranchId = Data.BranchId;
                model.BranchName = Data.BranchName;
                model.DocDate = Data.DocDate;
                model.EntryDate = Data.EntryDate;
                model.Reference = Data.Reference;
                model.Remarks = Data.Remarks;
                model.SupplierName = Data.SupplierName;
                model.SupplierId = Data.SupplierId;
                model.IsDimmed = IsDimmed;
                model.StockInReturnHeaderId = Data.BaseId;
                model.ReasonName = Data.ReasonName;


                return View(model);

            }

            else
                return View(model);
        }


        public IActionResult GetStockInReturnDetails(DataSourceLoadOptions loadOptions, int StockInReturnHeaderId)
        {
            var Data = _stockInReturnDetailService.GetStockInReturnDetails(StockInReturnHeaderId);
            var data = DataSourceLoader.Load(Data, loadOptions);
            return Json(data);


        }


        [HttpPost]
        public IActionResult Save(StockInReturnVm model)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();

            var header = new StockInReturnHeaderType()
            {
                BranchId = model.BranchId,
                Reference = model.Reference,
                Remarks = model.Remarks,
                Notes = null,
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
                SupplierId = model.SupplierId,
                IsClosed = false,
                Claimed = false,
                ReturnReasonId = model.ReturnReasonId,
                NetValue = model.NetValue,
                TotalAddedDiscount =model.TotalAddedDiscount,
                TotalDiscount =model.TotalDiscount,
                TotalPrice=model.TotalPrice,
                VatValue=model.VatValue
            };

            var detailList = new List<StockInReturnDetailType>();
            var serial = 1;
            foreach (var item in model.StockInReturnList)
            {
                var detail = new StockInReturnDetailType();
                detail.Remarks = null;
                detail.BatchNumber = item.BatchNumber;
                detail.ConsumerPrice = item.ConsumerPrice;
                detail.ActionDate = DateTime.Now;
                detail.ActionType = model.RequestId == 0 ? "I" : "U";
                detail.DocHeaderId = null;
                detail.Hide = false;
                detail.ItemId = item.ItemId;
                detail.Notes = null;
                detail.ItemPackageId = item.ItemPackageId; //----------->> fuck area
                detail.ExpireDate = item.ExpireDate;
                detail.Price = item.Price;
                detail.Quantity = item.Quantity;
                detail.StockInQuantity = item.StockInQuantity;
                detail.Value = item.Value;
                detail.Serial = serial;
                detail.BonusQuantity = item.BonusQuantity;
                detail.StockInQuantityBonus = item.StockInQuantityBonus;
                detail.PurchaseOrderHeaderId = item.PurchaseOrderId;
                detail.StockInHeaderId = item.StockInHeaderId;
                detail.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                detail.AddedDiscountPercent = item.AddedDiscountPercent;
                detail.DiscountPercent = item.DiscountPercent;
                detail.AddedDiscountValue = item.AddedDiscountValue;
                detail.DiscountValue = item.DiscountValue;
                detail.TotalPrice = item.TotalPrice;
                detail.TotalValue = item.TotalValue;
                detail.VatValue = item.VatValue;
                detail.NetValue = item.NetValue;
                detailList.Add(detail);
                serial++;
            }

            if (model.RequestId == 0)
            {
                result = _requestService.Request_AddRequestStockInReturn(11, null, UserName, UserId, IPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;

                //Logs
                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.StockInReturnHeadersRequest, null, SerializeObject(header), requestId);
                _logService.AddLog(LogData.StockInReturnDetailsRequest, null, SerializeObject(detailList), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestStockInReturn(11, model.RequestId, UserName, UserId, IPAddress, header.ObjectToDataTable(), detailList.ListToDataTable());
                result.STATUS = true;

                //Logs
                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.StockInReturnHeaderRequestDef).Select(x=>x.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.StockInReturnDetailRequestDef).Select(s=>s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.StockInReturnHeadersRequest, oldHeader, SerializeObject(header), model.RequestId);
                _logService.AddLog(LogData.StockInReturnDetailsRequest, oldDetail, SerializeObject(detailList), model.RequestId);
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