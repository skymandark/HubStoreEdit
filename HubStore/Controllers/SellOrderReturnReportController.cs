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
    public class SellOrderReturnReportController : Controller
    {
        private readonly IStockOutReturnHeaderService _stockoutOrderReturnHeaderService;
        private readonly IStockOutReturnDetailService _stockoutOrderReturnDetailService;
        private readonly IClientService _clientService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly ISellOrderDetailsService _sellOrderDetailsService;


        public SellOrderReturnReportController(IStockOutReturnHeaderService stockoutOrderReturnHeaderService, IStockOutReturnDetailService stockOrderReturnDetailService, IClientService clientService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IBranchService branchService, ISellOrderDetailsService sellOrderDetailsService)
        {
            _stockoutOrderReturnHeaderService = stockoutOrderReturnHeaderService;
            _stockoutOrderReturnDetailService = stockOrderReturnDetailService;
            _clientService = clientService;
            _itemService = itemService;
            _packageService = packageService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _sellOrderDetailsService = sellOrderDetailsService;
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
            var data = DataSourceLoader.Load(_stockoutOrderReturnHeaderService.GetSoReturnHeaderInDetail().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new SellOrderReturnReportVm(); // Base Model
            var detailList = new List<SoReturnDetailDto>(); // Model List Of Details
            var header = _stockoutOrderReturnHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // Invoice Header
            var returnDetailList = _stockoutOrderReturnDetailService.GetAll().AsQueryable().Include(n => n.ItemPackage)
                .Where(x => x.StockOutReturnHeaderId == id).ToList(); // Invoice Detail
            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();
            var branchId = _stockoutOrderReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == header.BaseId)
                .Select(s => s.BranchId).FirstOrDefault();
            var branchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == branchId)
                .Select(s => s.Name_Arab).FirstOrDefault();
            var totalReturnValue = returnDetailList.Sum(x => x.TotalValue);
            var soItemCount = _stockoutOrderReturnDetailService.GetAll().AsQueryable().Where(x => x.BaseId == header.BaseId).Select(s => s.ItemId).Count();
            //var poItemCount = returnDetailList.Distinct(d=>d.ItemId).Select(x => x.BaseId).Count();
            var soReturnCount = returnDetailList.Distinct(d => d.ItemId).Select(x => x.Quantity).Count(w => w.GetValueOrDefault() > 0);
            if (header != null)
            {
                foreach (var myReturn in returnDetailList)
                {
                    var detail = new SoReturnDetailDto
                    {
                        Quantity = myReturn.Quantity,
                        ItemId = myReturn.ItemId,
                        ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == myReturn.ItemId)
                            .Select(e => e.NameArab).FirstOrDefault(),
                        Price = myReturn.Price,
                        Serial = myReturn.Serial,
                        Remarks = myReturn.Remarks,
                        PackageId = myReturn.ItemPackageId, //------------>>> fuck area
                        PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == myReturn.ItemPackage.PackageId)
                            .Select(e => e.NameArab).FirstOrDefault(), //------------>>> fuck area
                        TotalValue = myReturn.TotalValue,
                        TotalPrice = myReturn.TotalPrice,
                        NetValue = myReturn.NetValue,
                        VatValue = myReturn.VatValue,
                        AddedDiscountValue = myReturn.AddedDiscountValue,
                        MainDiscountValue = myReturn.DiscountValue,
                        TotalAddedDiscountPercent = myReturn.AddedDiscountPercent,
                        TotalDiscountPercent = myReturn.DiscountPercent
                    };
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];

                model = new SellOrderReturnReportVm
                {
                    BaseId = header.ReceiptId,
                    Remarks = header.Remarks,
                    SellOrderId = header.BaseId,
                    Reference = header.Reference,
                    ClientId = header.ClientId,
                    BranchId = header.BranchId,
                    BranchName = branchName,
                    ClientName = _clientService.GetAll().AsQueryable().Where(w => w.BaseId == header.ClientId)
                        .Select(e => e.NameArab).FirstOrDefault(),
                    TotalValue = totalReturnValue,
                    SoItemCount = soItemCount,
                    ItemReturnCount = soReturnCount,
                    DocDate = header.DocDate,
                    IsDeleted = header.IsDeleted,
                    SellEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    SoReturnDetailList = detailList,
                    TotalPrice = header.TotalPrice,
                    NetValue = header.NetValue,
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