using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerfulExtensions.Linq;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class StockInReturnReportController : Controller
    {
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISupplierService _supplierService;

        public StockInReturnReportController(IStockInReturnHeaderService stockInReturnHeaderService, IStockInReturnDetailService stockInReturnDetailService, ISystemUtilityService systemUtilityService, IBranchService branchService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IItemService itemService, IPackageService packageService, ISupplierService supplierService)
        {
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _itemService = itemService;
            _packageService = packageService;
            _supplierService = supplierService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userCanDo = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View(userCanDo);
        }

        public IActionResult Read(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_stockInReturnHeaderService.GetStockInReturnHeader().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }


        public IActionResult Details(int id)
        {
            var model = new StockInReturnReport(); // Base Model

            var detailList = new List<StockInReturnDetailVm>(); // Model List Of Details

            var header = _stockInReturnHeaderService.GetStockInReturnHeaderById(id); // Return Header
            var returnDetailList = _stockInReturnDetailService.GetStockInReturnDetails(id); // Return Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            if (header != null)
            {
                var branchId = header.BranchId;
                var branchName = header.BranchName;

                var totalReturnValue = returnDetailList.Sum(x => x.TotalValue);

                var poReturnCount = returnDetailList.Distinct(d => d.ItemId).Select(x => x.Quantity).Count(w => w.GetValueOrDefault() > 0);

                foreach (var myReturn in returnDetailList)
                {
                    var detail = new StockInReturnDetailVm
                    {
                        BonusQuantity = myReturn.BonusQuantity,
                        Quantity = myReturn.Quantity,
                        ItemId = myReturn.ItemId,
                        ItemName = myReturn.ItemName,
                        Price = myReturn.Price,
                        Value = myReturn.TotalValue,
                        Serial = myReturn.Serial,
                        Remarks = myReturn.Remarks,
                        ItemPackageId = myReturn.ItemPackageId,
                        PackageName = myReturn.PackageName,
                        PurchaseOrderHeaderId = myReturn.PurchaseOrderReceiptId,
                        StockInReturnHeaderId = myReturn.StockInReturnReceiptId,
                        StockInHeaderId = myReturn.StockInReceiptId,
                        TotalPrice = myReturn.TotalPrice,
                        NetValue = myReturn.NetValue,
                        TotalValue = myReturn.TotalValue,
                        VatValue = myReturn.VatValue,
                        AddedDiscountValue = myReturn.AddedDiscountValue,
                        AddedDiscountPercent = myReturn.AddedDiscountPercent,
                        DiscountPercent = myReturn.DiscountPercent,
                        DiscountValue = myReturn.DiscountValue,
                        ExpireDate = myReturn.ExpireDate
                    };
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];
                model = new StockInReturnReport()
                {
                    BaseId = header.ReceiptId,
                    Remarks = header.Remarks,
                    Reference = header.Reference,
                    SupplierId = header.SupplierId,
                    BranchId = header.BranchId,
                    BranchName = branchName,
                    SupplierName = header.SupplierName,
                    TotalValue = totalReturnValue,
                    ItemReturnCount = poReturnCount,
                    DocDate = header.DocDate,
                    IsDeleted = header.IsDeleted,
                    PurchaseEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    StockInReturnDetailList = detailList,
                    NetValue = header.NetValue,
                    TotalPrice = header.TotalPrice,
                    TotalAddedDiscount = header.TotalAddedDiscount,
                    TotalDiscount = header.TotalDiscount,
                    VatValue = header.VatValue,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2
                };
            }

            return View(model);
        }
    }
}