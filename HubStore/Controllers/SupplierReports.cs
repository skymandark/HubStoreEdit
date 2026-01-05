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
using static HubStore.Helpers.Helpers;


namespace HubStore.Controllers
{
    [Authorize]
    public class SupplierReports : Controller
    {
        private readonly IBranchService _branchService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;

        public SupplierReports(IBranchService branchService , ISupplierInvoiceDetailService supplierInvoiceDetailService , ISectionService sectionService , IMainItemService mainItemService , ISubItemService subItemService , ISupplierService supplierService , IPurchaseOrderDetailsService purchaseOrderDetailsService)
        {
            _branchService = branchService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _supplierService = supplierService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
        }

        #region SalesInDetailReport

        [AuthorizedAction]
        public IActionResult Purchases()
        {
            var userId = HttpContext.Session.GetString("UserId");


            var branches = _branchService.GetAll().AsQueryable().OrderBy(x=>x.Name_Arab).Where(x => x.BaseId != 0).Select(x => new BranchNames
            {
                BranchId = x.BaseId,
                BranchName = x.Name_Arab
            }).ToList();

            var sections = _sectionService.GetAll().AsQueryable().OrderBy(x=>x.SectionName).Select(x => new SectionDto()
            {
                SectionId = x.BaseId,
                SectionName = x.SectionName
            }).ToList();

            var mainItems = _mainItemService.GetAll().AsQueryable().OrderBy(x=>x.MainItemName).Select(x => new MainItemDto()
            {
                MainItemId = x.BaseId,
                MainItemName = x.MainItemName
            }).ToList();

            var subItems = _subItemService.GetAll().AsQueryable().OrderBy(x=>x.SubItemName).Select(x => new SubItemDto()
            {
                SubItemId = x.BaseId,
                SubItemName = x.SubItemName
            }).ToList();

            var suppliers = _supplierService.GetAll().AsQueryable().OrderBy(x=>x.Name_Arab).Select(x => new SupplierDto()
            {
                SupplierId = x.BaseId,
                SupplierName = x.Name_Arab
            }).ToList();

            var salesReport = new PurchasesInvoicedReport()
            {
                Branches = branches,
                MainItems = mainItems,
                Sections = sections,
                SubItems = subItems,
                Suppliers = suppliers,
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };

            salesReport.UserCanDoDto = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View(salesReport);
        }

        public IActionResult GetSalesInDetail(DataSourceLoadOptions loadOptions, bool firstTime, DateTime fromDate, DateTime toDate, int? branchId)
        {
            if (firstTime)
            {
                var returnEmpty = DataSourceLoader.Load(new List<PurchasesInvoicedReportDto>(), loadOptions);
                return Json(returnEmpty);
            }
            else
            {
                var data = _supplierInvoiceDetailService.GetPurchasesInvoiced(fromDate, toDate, branchId);
                var result = DataSourceLoader.Load(data, loadOptions);
                return Json(result);
            }
        }

        #endregion


        #region RecentChangesInLastTwoPrices
        [AuthorizedAction]
        public IActionResult ChangeInPrice()
        {
            var userId = HttpContext.Session.GetString("UserId");

            var model = new ChangeInPriceVm()
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };

            model.UserCanDoDto = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };

            return View(model);
        }

        public IActionResult GetChangePrices(DataSourceLoadOptions loadOptions, DateTime fromDate , DateTime toDate , decimal? percent)
        {
            var data = _purchaseOrderDetailsService.GetChangeInPrices(fromDate,toDate,percent);
            var result = DataSourceLoader.Load(data, loadOptions);
            return Json(result);
        }

        #endregion
    }
}
