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
using static HubStore.Helpers.Helpers;

namespace MedicalStore.Controllers
{
    [Authorize]
    public class SellOrderReportController : Controller
    {
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly ISellOrderDetailsService _sellOrderDetailsService;
        private readonly IBranchService _branchService;
        private readonly IClientService _clientService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISystemUtilityService _systemUtilityService;

        public SellOrderReportController(ISellOrderHeaderService sellOrderHeaderService, ISellOrderDetailsService sellOrderDetailsService, IBranchService branchService, IClientService clientService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService)
        {
            _sellOrderHeaderService = sellOrderHeaderService;
            _sellOrderDetailsService = sellOrderDetailsService;
            _branchService = branchService;
            _clientService = clientService;
            _itemService = itemService;
            _packageService = packageService;
            _systemUtilityService = systemUtilityService;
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
            var data = DataSourceLoader.Load(_sellOrderHeaderService.GetSellOrderDetail().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }


        // Details of the Report

        public IActionResult Details(int id)
        {
            var model = new SellOrderReportVm(); // Base Model

            var detailList = new List<SellOrderDetailReportVm>(); // Model List Of Details

            var header = _sellOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // SellOrder Header
            var SellOrderDetailList = _sellOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == id).ToList(); // SellIOrder Report Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            if (header != null)
            {
                foreach (var sellOrder in SellOrderDetailList)
                {
                    var detail = new SellOrderDetailReportVm
                    {
                        ItemId = sellOrder.ItemId,
                        ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == sellOrder.ItemId)
                            .Select(e => e.NameArab).FirstOrDefault(),
                        AddedDiscountValue = sellOrder.AddedDiscountValue,
                        AddedDiscountPercent = (sellOrder.AddedDiscountPercent ?? 0),
                        MainDiscountPercent = (sellOrder.MainDiscountPercent ?? 0),
                        MainDiscountValue = sellOrder.MainDiscountValue,
                        BonusQuantity = sellOrder.BonusQuantity,
                        Serial = sellOrder.Serial,
                        TotalValue = sellOrder.TotalValue,
                        NetValue = sellOrder.NetValue,
                        Price = sellOrder.Price,
                        Quantity = Convert.ToInt32(sellOrder.Quantity),
                        VatValue = sellOrder.VatValue,
                        TotalPrice = sellOrder.TotalPrice,
                        //PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == sellOrder.PackageId)
                        //    .Select(q => q.NameArab).FirstOrDefault() //----------->>> fuck area
                    };
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];

                model = new SellOrderReportVm
                {
                    BaseId = header.ReceiptId,
                    BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    ClientName = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == header.ClientId)
                        .Select(s => s.NameArab).FirstOrDefault(),
                    ClientId = header.ClientId,
                    DocDate = header.DocDate,
                    //InvoiceId = header.,
                    NetAfterTax = header.NetValue,
                    Reference = header.Reference,
                    Remarks = header.RemarksArab,
                    TotalValue = header.TotalValue,
                    NetValue = header.NetValue,
                    TotalPrice = header.TotalPrice,
                    VatPercent = header.VatPercent * 100,
                    VatValue = header.VatValue,
                    PurchaseEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    SellOrderDetailList = detailList,
                    TotalAddedDiscount = header.TotalAddedDiscount,
                    TotalDiscount = header.TotalDiscount,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId.GetValueOrDefault()).BranchClassificationId != 2
                };
            }

            return View(model);
        }


    }
}