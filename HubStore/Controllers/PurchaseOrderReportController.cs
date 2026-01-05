using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    public class PurchaseOrderReportController : Controller
    {
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IBranchService _branchService;
        private readonly ISupplierService _supplierService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISystemUtilityService _systemUtilityService;

        public PurchaseOrderReportController(IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IBranchService branchService, ISupplierService supplierService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService)
        {
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _branchService = branchService;
            _supplierService = supplierService;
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
            var data = DataSourceLoader.Load(_purchaseOrderHeaderService.GetPurchaseOrderDetail().OrderByDescending(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new PurchaseOrderReport(); // Base Model

            var detailList = new List<PurchaseOrderDetailDto>(); // Model List Of Details

            var header = _purchaseOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // Po Header
            var poDetailList = _purchaseOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.PurchaseOrderId == id).ToList(); // Po Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            if (header != null)
            {
                foreach (var po in poDetailList)
                {
                    var detail = new PurchaseOrderDetailDto
                    {
                        ItemId = po.ItemId,
                        ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == po.ItemId)
                            .Select(e => e.NameArab).FirstOrDefault(),
                        AddedDiscountValue = po.AddedDiscountValue,
                        AddedDiscountPercent = (po.AddedDiscountPercent ?? 0),
                        MainDiscountPercent = (po.MainDiscountPercent ?? 0),
                        MainDiscountValue = po.MainDiscountValue,
                        BonusQuantity = po.BonusQuantity,
                        Serial = po.Serial,
                        ItemValue = po.TotalValue,
                        ItemNetValue = po.NetValue,
                        ItemPrice = po.Price,
                        ItemQuantity = Convert.ToInt32(po.Quantity),
                        ItemVatValue = po.VatValue,
                        PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == po.ItemPackageId) 
                            .Select(q => q.NameArab).FirstOrDefault(), //------->>> fuck area
                        VatValue = po.VatValue.GetValueOrDefault(),
                        TotalPrice = po.TotalPrice,
                        NetValue = po.NetValue.GetValueOrDefault(),
                        TotalValue = po.TotalValue,

                      

                    };
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];
                model = new PurchaseOrderReport
                {
                    BaseId = header.ReceiptId,
                    BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    SupplierName = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == header.SupplierId)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    SupplierId = header.SupplierId,
                    DocDate = header.DocDate,
                    InvoiceId = header.InvoiceId,
                    NetValue = header.NetValue,
                    Reference = header.Reference,
                    Remarks = header.RemarksArab,
                    TotalValue = header.TotalValue,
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
                    PurchaseOrderDetailList = detailList,
                    TotalDeduction = detailList.Sum(x => x.MainDiscountValue) + detailList.Sum(x => x.AddedDiscountValue),
                    TotalNetValue = detailList.Sum(x => x.ItemNetValue),
                    TotalAllValue = detailList.Sum(x => x.ItemValue),
                    TotalBonusQuantity = detailList.Sum(x => x.BonusQuantity.GetValueOrDefault()),
                    TotalQuantityWithoutBonus = detailList.Sum(x => x.ItemQuantity),
                    TotalQuantityWithBonus = detailList.Sum(x => x.BonusQuantity.GetValueOrDefault()) + detailList.Sum(x => x.ItemQuantity),
                    NetBeforeTax = detailList.Sum(x => x.ItemValue) - (detailList.Sum(x => x.MainDiscountValue) + detailList.Sum(x => x.AddedDiscountValue)),
                    TotalPrice = header.TotalPrice,
                    TotalDiscount = header.TotalDiscount,
                    TotalAddedDiscount = header.TotalAddedDiscount,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2,

                    POQuantitties = detailList.Count(),
                    //PONQuantities = detailList.Count(x=>x.IsNew.GetValueOrDefault()),
                    //POZQuantities = detailList.Count(x => x.IsZeroStock.GetValueOrDefault())



                };
            }

            return View(model);
        }
    }
}