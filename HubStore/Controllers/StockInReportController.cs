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

namespace HubStore.Controllers
{
    [Authorize]
    public class StockInReportController : Controller
    {
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly IItemService _itemService;
        private readonly ISupplierService _supplierService;
        private readonly IPackageService _packageService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IDocDetailService _docDetailService;

        public StockInReportController(IStockInHeaderService stockInHeaderService, IStockInDetailService stockInDetailService, ISystemUtilityService systemUtilityService, IBranchService branchService, IItemService itemService, ISupplierService supplierService, IPackageService packageService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IDocDetailService docDetailService)
        {
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _itemService = itemService;
            _supplierService = supplierService;
            _packageService = packageService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _docDetailService = docDetailService;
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
            var query = _stockInHeaderService.GetStockIneHeaderInDetail().OrderByDescending(x => x.BaseId);
            var dataList = query.ToList();
            foreach (var item in dataList)
            {
                if (item.DocHeaderId > 0)
                {
                    try
                    {
                        item.Photos = _docDetailService.GetPhotos(item.DocHeaderId.Value).Select(x => x.FileUrl).ToList();
                    }
                    catch (Exception ex)
                    {
                        item.Photos = new List<string>();
                    }
                }
                else
                {
                    item.Photos = new List<string>();
                }
            }
            var data = DataSourceLoader.Load(dataList.AsQueryable(), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new StockInReport(); // Base Model
            var purchaseOrderReceiptId = 0;
            var detailList = new List<StockInDetailDto>(); // Model List Of Details

            var header = _stockInHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // StockIn Header
            var stockInDetailList = _stockInDetailService.GetAll().AsQueryable().Include(n => n.ItemPackage)
                .Where(x => x.StockInId == id).ToList(); // StockIn Detail
            if (header?.PurchaseOrderId != null)
                purchaseOrderReceiptId = _purchaseOrderHeaderService.GetID(header.PurchaseOrderId.GetValueOrDefault()).ReceiptId;

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            var itemCount = _purchaseOrderDetailsService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == header.PurchaseOrderId).Select(s => s.ItemId).Count();
            //var itemCount = stockInDetailList.Distinct(d => d.ItemId).Select(x => x.BaseId).Count();
            var itemReceivedCount = stockInDetailList.Distinct(d => d.ItemId).Select(x => x.QuantityReceived).Count(w => w.GetValueOrDefault() > 0);
            var bonusReceivedCount = stockInDetailList.Where(x => x.BonusReceived > 0).Distinct(d => d.ItemId).Select(x => x.BonusReceived).Count();

            if (header != null)
            {
                foreach (var stockIn in stockInDetailList)
                {
                    var detail = new StockInDetailDto
                    {
                        QuantityReceived = stockIn.QuantityReceived,
                        ItemId = stockIn.ItemId,
                        ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == stockIn.ItemId)
                            .Select(e => e.NameArab).FirstOrDefault(),
                        Serial = stockIn.Serial,
                        RemarksArab = stockIn.RemarksArab,
                        PackageId = stockIn.ItemPackageId, //----------------->> fuck area
                        PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == stockIn.ItemPackageId)  //-------->> fuck area
                            .Select(e => e.NameArab).FirstOrDefault(),
                        PurchaseOrderQuantity = stockIn.PurchaseOrderQuantity,
                        BonusQuantity = stockIn.BonusQuantity,
                        BonusComment = stockIn.BonusComment,
                        ExpireDate = stockIn.ExpireDate,
                        BonusExpireDate = stockIn.BonusReceived == 0 ? null : stockIn.ExpireDate,
                        BonusReceived = stockIn.BonusReceived,
                        TotalQty = stockIn.BonusReceived.GetValueOrDefault() +
                                   stockIn.QuantityReceived.GetValueOrDefault(),
                        TotalPrice = stockIn.TotalPrice,
                        TotalAddedDiscount = stockIn.AddedDiscountValue,
                        NetValue = stockIn.NetValue,
                        TotalDiscount = stockIn.DiscountValue,
                        VatValue = stockIn.VatValue,
                        TotalValue = stockIn.TotalValue,
                        TotalAddedDiscountPercent = stockIn.AddedDiscountPercent,
                        TotalDiscountPercent = stockIn.DiscountPercent,
                        ConsumerPrice = stockIn.ConsumerPrice
                    };
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];
                model = new StockInReport()
                {
                    BaseId = header.ReceiptId,
                    Notes = header.Notes,
                    PurchaseOrderId = purchaseOrderReceiptId,
                    SupplierId = header.SupplierId,
                    BranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId)
                        .Select(s => s.Name_Arab).FirstOrDefault(),
                    SupplierName = _supplierService.GetAll().AsQueryable().Where(w => w.BaseId == header.SupplierId)
                        .Select(e => e.Name_Arab).FirstOrDefault(),
                    ItemCount = itemCount,
                    DocDate = header.DocDate,
                    IsDeleted = header.IsDeleted,
                    BranchId = header.BranchId,
                    InvoiceIssued = header.InvoiceIssued,
                    BonusReceivedCount = bonusReceivedCount,
                    ItemsReceivedCount = itemReceivedCount,
                    PurchaseEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    StockInDetailList = detailList,
                    NetValue = header.NetValue,
                    VatValue = header.VatValue,
                    TotalPrice = header.TotalPrice,
                    AddedDiscountValue = header.TotalAddedDiscount,
                    MainDiscountValue = header.TotalDiscount,
                    TotalValue = header.TotalValue,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2
                };
            }

            return View(model);
        }
    }
}