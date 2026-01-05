using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Service.Extensions;

namespace HubStore.Controllers
{
    [Authorize]
    public class StockReportController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly IItemOpenBalanceService _itemOpenBalanceService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IVendorService _vendorService;
        private readonly IItemBalanceService _itemBalanceService;

        public StockReportController(IBranchService branchService, IItemOpenBalanceService itemOpenBalanceService,
            ISystemUtilityService systemUtilityService, IItemCurrentBalanceService itemCurrentBalanceService,
            IVendorService vendorService, IItemBalanceService itemBalanceService)
        {
            _vendorService = vendorService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _systemUtilityService = systemUtilityService;
            _itemOpenBalanceService = itemOpenBalanceService;
            _branchService = branchService;
            _itemBalanceService = itemBalanceService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var model = new ItemOpenBalanceStockReport();
            ViewBag.Branches = new SelectList(_branchService.GetAll().Where(x => x.BaseId != 0).OrderBy(x => x.Name_Arab).ToList(), "BaseId", "Name_Arab");
            model.vendors = _vendorService.GetAll().Select(x => new VendorDto { VendorId = x.BaseId, VendorName = x.NameArab }).ToList();
            return View(model);
        }

        public IActionResult ReadItemOpenBalances(DataSourceLoadOptions loadOptions, int[] BranchesList, int IsPrint, bool IsGrouped, int vendorId)
        {
            IEnumerable<ItemOpenBalanceStockReport> itemOpenBalanceResult = _itemCurrentBalanceService.GetitemCurrentBalancesForStockReport(BranchesList, IsGrouped, vendorId);

            // قائمة الأصناف اللي هتتعرض بالمتر
            var meterBasedItems = new List<int> { 169, 222, 223, 224, 320, 250, 249 };

            // قائمة الأصناف اللي هتتعرض بالرزمة
            var bundleBasedItems = new List<int> { 467, 269, 17, 18, 526 };

            // جمع جميع ItemIds من النتائج
            var itemIds = itemOpenBalanceResult.Select(x => x.ItemId).Distinct().ToList();

            // استدعاء الدالة المحسّنة مرة واحدة فقط للحصول على جميع الأرصدة
            var itemBalances = GetItemBalanceValue(itemIds, BranchesList);

            // Group by ItemId to merge duplicates
            itemOpenBalanceResult = itemOpenBalanceResult.GroupBy(x => x.ItemId).Select(g => new ItemOpenBalanceStockReport
            {
                Serial = g.First().Serial,
                Branch = g.First().Branch,
                OpenQuantity = g.Sum(x => x.OpenQuantity),
                // استخدام الأرصدة المحسوبة مسبقاً بدلاً من الاستدعاء المتكرر
                BalanceQuantity = (int)BranchesList.Sum(branchId =>
                    itemBalances.ContainsKey((g.Key, branchId)) ? itemBalances[(g.Key, branchId)] : 0),
                CostPrice = g.Average(x => x.CostPrice),
                PackageId = g.First().PackageId,
                Package = g.First().Package,
                StockDate = g.First().StockDate,
                BranchId = g.First().BranchId,
                ExpireDate = g.First().ExpireDate,
                ConsumerPrice = g.First().ConsumerPrice,
                BatchNumber = g.First().BatchNumber,
                // تحديد اسم الفئة حسب نوع الصنف
                PackageName = meterBasedItems.Contains(g.Key) ? "متر" :
                              bundleBasedItems.Contains(g.Key) ? "رزمة" :
                              g.First().PackageName,
                BranchName = g.First().BranchName,
                SectionId = g.First().SectionId,
                CostValue = g.Sum(x => x.CostValue),
                SectionName = g.First().SectionName,
                MainItemId = g.First().MainItemId,
                MainItemName = g.First().MainItemName,
                SubItemId = g.First().SubItemId,
                SubItemName = g.First().SubItemName,
                ItemId = g.Key,
                ItemName = g.First().ItemName,
                ItemNameEng = g.First().ItemNameEng,
                WatchCostPrice = g.First().WatchCostPrice,
                ItemPackageId = g.First().ItemPackageId,
                VendorId = g.First().VendorId,
                VendorName = g.First().VendorName,
                vendors = g.First().vendors,
                StockAccount = g.First().StockAccount
            }).ToList();


            if (IsPrint == 0)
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
                                var items = itemOpenBalanceResult.Where(item => EF.Functions.Like(item.ItemName, newTerm));
                                return Json(DataSourceLoader.Load(items, loadOptions));
                            }
                        }
                    }
                }
                var data = DataSourceLoader.Load(itemOpenBalanceResult.AsQueryable(), loadOptions);
                return Json(data);
            }
            else
            {
                var PrintData = new PrintStockReportVm();
                PrintData.DetailedList = itemOpenBalanceResult.ToList();
                PrintData.CompanyNameArab = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyNameEng = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyDescAr = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyDescEng = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyEmail = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyTelephone = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault();
                PrintData.CompanyAddress = _systemUtilityService.GetAll().AsQueryable().Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault();
                return View("Details", PrintData);
            }
        }

        public Dictionary<(int itemId, int branchId), decimal> GetItemBalanceValue(List<int> itemIds, int[] branchIds)
        {
            var results = new Dictionary<(int, int), decimal>();

            foreach (var itemId in itemIds)
            {
                foreach (var branchId in branchIds)
                {
                    var openingBalance = _itemBalanceService.GetItemOpenBalance(itemId, branchId);
                    var transactions = _itemBalanceService.ItemTransactionSheet(itemId, DateTime.MinValue, DateTime.MaxValue, branchId);
                    var lastBalance = transactions.LastOrDefault()?.Balance;
                    results[(itemId, branchId)] = lastBalance ?? openingBalance;
                }
            }

            return results;
        }

        public bool GetUserFlag(int flag)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var Result = Helpers.Helpers.CheckValidFlag(flag, UserId);
            return Result;
        }
    }
}