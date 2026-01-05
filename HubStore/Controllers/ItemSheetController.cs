using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using HubStore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.HubStore.Services;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class ItemSheetController : Controller
    {
        private readonly IItemService _itemService;
        private readonly IItemBalanceService _itemBalanceService;
        private readonly IBranchService _branchService;
        private readonly ISystemUtilityService _systemUtilityService;
      
        public ItemSheetController( IItemService itemService, IItemBalanceService itemBalanceService, IBranchService branchService, ISystemUtilityService systemUtilityService)
        {
            _systemUtilityService = systemUtilityService;
            _itemService = itemService;
            _itemBalanceService = itemBalanceService;
            _branchService = branchService;
            
        }

        [AuthorizedAction]
        public IActionResult Index(DateTime fromDate, DateTime toDate, int? branchId, string branchName, int? itemId, string itemName, int? transactionTypeId)
        {
            var userId = HttpContext.Session.GetString("UserId");


            var model = new ItemSheetVm()
            {
                BranchId = branchId,
                BranchName = branchName,
                FromDate = fromDate != DateTime.MinValue ? fromDate : DateTime.Today,
                ToDate = toDate != DateTime.MinValue ? toDate : DateTime.Today,
                ItemId = itemId,
                ItemName = itemName,
                TransactionTypeId = transactionTypeId
            };

            model.UserCanDoDto = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };

            return View(model);
        }

        public IActionResult GetItemOpenBalance(int ItemId, int branchId)
        {

            var Data = _itemBalanceService.GetItemOpenBalance(ItemId, branchId);
            return Json(Data);
        }

        public IActionResult GetTransactions(int itemId, DateTime fDate, DateTime tDate, int branchId, int IsPrint, int? transactionTypeId)
        {
            var data = _itemBalanceService.ItemTransactionSheet(itemId, fDate, tDate, branchId);
            if (IsPrint == 0)
            {
                data = transactionTypeId != null ? data.Where(x => x.TransactionTypeId == transactionTypeId) : data;
                return Json(data);
            }
            else
            {
                var PrintData = new ItemSheetPrintVm();
                PrintData.DetailedList = transactionTypeId != null ? data.Where(x => x.TransactionTypeId == transactionTypeId) : data;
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


        public JsonResult GetItemName(string term)
        {
            var itemList = _itemService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                ItemName = x.NameArab,
                ItemId = x.BaseId
            }).Take(20).ToList();
            return Json(itemList);
        }



        public JsonResult GetItemId(int term)
        {
            var itemList = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                ItemName = x.NameArab,
                ItemId = x.BaseId
            }).Take(20).ToList();
            return Json(itemList);
        }


        public JsonResult GetBranchName(string term)
        {
            var branchList = _branchService.GetAll().AsQueryable().Where(x => x.Name_Arab.Contains(term)).Select(x => new
            {
                value = x.Name_Arab,
                label = x.Name_Arab,
                BranchName = x.Name_Arab,
                BranchId = x.BaseId
            }).Take(20).ToList();
            return Json(branchList);
        }

        public JsonResult GetBranchId(int term)
        {
            var branchList = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                BranchName = x.Name_Arab,
                BranchId = x.BaseId
            }).Take(20).ToList();
            return Json(branchList);
        }


    }
}