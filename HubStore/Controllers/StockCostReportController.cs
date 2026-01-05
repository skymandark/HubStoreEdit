using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Service.Extensions;


namespace HubStore.Controllers
{
    [Authorize]
    public class StockCostReportController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        public StockCostReportController(IBranchService branchService, IItemCurrentBalanceService itemCurrentBalanceService)
        {
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _branchService = branchService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var Details = new List<StockCostReportDto>();
            ViewBag.Branches = new SelectList(_branchService.GetAll().Where(x => x.BaseId != 0).OrderBy(x => x.Name_Arab).ToList(), "BaseId", "Name_Arab");
            return View();
        }

        public IActionResult GetStockCostBalances(DataSourceLoadOptions loadOptions, int[] BranchesList)
        {

            var itemOpenBalanceResult = _itemCurrentBalanceService.GetStockCostBalances(BranchesList).ToList();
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


    }
}
