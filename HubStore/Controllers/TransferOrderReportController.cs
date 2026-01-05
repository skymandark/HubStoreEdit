using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Dtos;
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
    public class TransferOrderReportController : Controller
    {
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly ITransferOrderDetailService _transferOrderDetailService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;

        public TransferOrderReportController(ITransferOrderHeaderService transferOrderHeaderService, ITransferOrderDetailService transferOrderDetailService, ISystemUtilityService systemUtilityService, IBranchService branchService, IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService)
        {
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _transferOrderDetailService = transferOrderDetailService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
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
            var data = DataSourceLoader.Load(_transferOrderHeaderService.GetAllTransferOrder().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var header = _transferOrderHeaderService.GetTransferOrderById(id); // TransferHeader
            var stockOutTotals = _stockOutDetailService.GetStockOutTotalsByTransferId(header.BaseId);
            var detail = from transferdetail in _transferOrderDetailService.GetTransferOrderDetailsById(id).ToList()
                         join stockOutDetail in stockOutTotals on transferdetail.ItemId equals stockOutDetail.ItemId into res from result in res.DefaultIfEmpty()
                         select new TransferOrderDetailsVm
                         {
                             BaseId = transferdetail.BaseId,
                             ItemName = transferdetail.ItemName,
                             TransferOrderId = transferdetail.TransferOrderId,
                             ItemId = transferdetail.ItemId,
                             CostPrice = transferdetail.CostPrice,
                             InQuantity = transferdetail.InQuantity,
                             OutQuantity = transferdetail.OutQuantity,
                             Price = transferdetail.Price,
                             Quantity = transferdetail.Quantity,
                             Serial = transferdetail.Serial,
                             RemarksArab = transferdetail.RemarksArab,
                             RemarksEng = transferdetail.RemarksEng,
                             TotalValue = result == null ? Math.Round(transferdetail.Quantity * transferdetail.Price,2) : result.TotalValue
                         };

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();
            var userName = header.UserDesc?.Split(";")[0].Split("=")[1];

            var model = new TransferOrderReportVm() // Base Model
            {
                TransferOrderHeader = header,
                TransferOrderDetails = detail.ToList(),
                CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                SellEmployee = userName,
                ShowCompanyInfo = _branchService.GetID(header.FromBranchId).BranchClassificationId != 2 && _branchService.GetID(header.ToBranchId).BranchClassificationId != 2
            };

            return View(model);
        }
    }
}
