using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerfulExtensions.Linq;
using static HubStore.Helpers.Helpers;

namespace MedicalStore.Controllers
{
    [Authorize]
    public class StockOutReportController : Controller
    {
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly IItemService _itemService;
        private readonly IClientService _clientService;
        private readonly IPackageService _packageService;
        private readonly ISellOrderDetailsService _sellOrderDetailsService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;

        public StockOutReportController(IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService, ISystemUtilityService systemUtilityService, IBranchService branchService, IItemService itemService, IClientService clientService, IPackageService packageService, ISellOrderDetailsService sellOrderDetailsService , ISellOrderHeaderService sellOrderHeaderService , ITransferOrderHeaderService transferOrderHeaderService)
        {
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _itemService = itemService;
            _clientService = clientService;
            _packageService = packageService;
            _sellOrderDetailsService = sellOrderDetailsService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _transferOrderHeaderService = transferOrderHeaderService;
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
            var data = DataSourceLoader.Load(_stockOutHeaderService.GetStockOutHeaderInDetail().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new StockOutReportVm(); // Base Model
            var sellOrderReceiptId = 0;
            var transferOrderId = 0;
            var detailList = new List<StockOutDetailReportDto>(); // Model List Of Details

            var header = _stockOutHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // StockOut Header
            var stockOutDetailList = _stockOutDetailService.GetAll().AsQueryable().Include(n => n.ItemPackage)
                .Where(x => x.StockOutHeaderId == id).ToList(); // StockOut Detail
            if (header?.SellOrderId != null)
                sellOrderReceiptId = _sellOrderHeaderService.GetID(header.SellOrderId.GetValueOrDefault()).ReceiptId;
            if (header?.TransferOrderId != null)
                transferOrderId = _transferOrderHeaderService.GetID(header.TransferOrderId.GetValueOrDefault()).ReceiptId;
            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            var itemCount = _sellOrderDetailsService.GetAll().AsQueryable().Where(x => x.SellOrderId == header.SellOrderId).Select(s => s.ItemId).Count();
            //var itemCount = stockInDetailList.Distinct(d => d.ItemId).Select(x => x.BaseId).Count();
            var itemReceivedCount = stockOutDetailList.Distinct(d => d.ItemId).Select(x => x.Quantity).Count();
            var bonusReceivedCount = stockOutDetailList.Distinct(d => d.ItemId).Select(x => x.BonusQuantity).Count(w => w.GetValueOrDefault() > 0);

            if (header != null)
            {
                foreach (var stockOut in stockOutDetailList)
                {
                    var detail = new StockOutDetailReportDto
                    {
                        ItemId = stockOut.ItemId,
                        ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == stockOut.ItemId)
                            .Select(e => e.NameArab).FirstOrDefault(),
                        Serial = stockOut.Serial,
                        RemarksArab = stockOut.RemarksArab,
                        PackageId = stockOut.ItemPackageId, // ------------>>> fuck area
                        PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == stockOut.ItemPackageId)  //------------>>> fuck area
                            .Select(e => e.NameArab).FirstOrDefault(),
                        Quantity = stockOut.Quantity,
                        BonusQuantity = stockOut.BonusQuantity,
                        ExpireDate = stockOut.ExpireDate,
                        BonusExpireDate = stockOut.BonusExpireDate,
                        TotalPrice = stockOut.TotalPrice,
                        NetValue = stockOut.NetValue,
                        VatValue = stockOut.VatValue,
                        TotalAddedDiscountPercent = stockOut.AddedDiscountPercent,
                        TotalValue = stockOut.TotalValue,
                        MainDiscountValue = stockOut.MainDiscountValue,
                        AddedDiscountValue = stockOut.AddedDiscountValue,
                        TotalDiscountPercent = stockOut.MainDiscountPercent,
                        ConsumerPrice = stockOut.ConsumerPrice,
                        BatchNumber = stockOut.BatchNumber,
                        CostPrice = stockOut.CostPrice
                    };
                    //  detail.QuantityReceived = stockOut.QuantityReceived;
                    //detail.BonusComment = stockOut.BonusComment;
                    //detail.BonusReceived = stockOut.BonusReceived;
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];

                model = new StockOutReportVm()
                {
                    BaseId = header.ReceiptId,
                    Notes = header.Notes,
                    SellOrderId = sellOrderReceiptId,
                    TransferOrderId = transferOrderId,
                    ClientId = header.ToBranch,
                    BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    ClientName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.ToBranch)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    ItemCount = itemCount,
                    DocDate = header.DocDate,
                    IsDeleted = header.IsDeleted,
                    BranchId = header.BranchId,
                    InvoiceIssued = header.InvoiceIssued,
                    BonusReceivedCount = bonusReceivedCount,
                    ItemsReceivedCount = itemReceivedCount,
                    SellEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    StockOutDetailReportDto = detailList,
                    TotalPrice = header.TotalPrice,
                    NetValue = header.NetValue,
                    VatValue = header.VatValue,
                    TotalAddedDiscount = header.TotalAddedDiscount,
                    TotalDiscount = header.TotalDiscount,
                    TotalValue = header.TotalValue,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2
                };
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult CancelStockOut(int id)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");

                // التحقق من الصلاحيات (اختياري)
                // if (!UserCanDo(userId, UserFlagData.DeleteStockOut))
                // {
                //     return Json(new { success = false, message = "ليس لديك صلاحية إلغاء إذن الصرف" });
                // }

                var result = _stockOutHeaderService.CancelStockOut(id, userId);

                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
    }
}