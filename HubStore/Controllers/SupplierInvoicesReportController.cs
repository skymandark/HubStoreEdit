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
using Microsoft.EntityFrameworkCore;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class SupplierInvoicesReportController : Controller
    {
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IBranchService _branchService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISupplierService _supplierService;
        private readonly IDocDetailService _docDetailService;

        public SupplierInvoicesReportController(ISupplierInvoiceHeaderService supplierInvoiceHeaderService, ISupplierInvoiceDetailService supplierInvoiceDetailService, ISystemUtilityService systemUtilityService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IBranchService branchService, IItemService itemService, IPackageService packageService, ISupplierService supplierService, IDocDetailService docDetailService)
        {
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _systemUtilityService = systemUtilityService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _branchService = branchService;
            _itemService = itemService;
            _packageService = packageService;
            _supplierService = supplierService;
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
            var data = DataSourceLoader.Load(_supplierInvoiceHeaderService.GetSupplierInvoiceHeaderInDetail().OrderByDescending(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new SupplierInvoiceReport(); // Base Model

            var detailList = new List<SupplierInvoiceDetailDto>(); // Model List Of Details

            var header = _supplierInvoiceHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // Invoice Header
            var invoiceDetailList = _supplierInvoiceDetailService.GetAll().AsQueryable().Include(n => n.ItemPackage)
                .Where(x => x.InvoiceHeaderId == id).ToList(); // Invoice Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            var branchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == header.BranchId)
                .Select(s => s.Name_Arab).FirstOrDefault();

            var totalInvoice = invoiceDetailList.Sum(x => x.Value);
            var itemCount = invoiceDetailList.Select(x => x.BaseId).Count();

            var PrevBalance = Helpers.Helpers.GetSupplierBalance(header.DocDate, header.SupplierId);
            var LastInvoicesValue = _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate < header.DocDate && x.Claimed == true).OrderByDescending(x => x.BaseId).Take(1).FirstOrDefault();

            if (LastInvoicesValue == null)
            {
                LastInvoicesValue = _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate < header.DocDate && x.Claimed == false).OrderBy(x => x.BaseId).Take(1).FirstOrDefault();
            }

            var PaidBalance = Helpers.Helpers.GetCreditSupplierVal(header.SupplierId, header.DocDate,LastInvoicesValue == null ? (DateTime?) null : LastInvoicesValue.DocDate);

            if (header != null)
            {
                foreach (var invoice in invoiceDetailList)
                {
                    var detail = new SupplierInvoiceDetailDto();
                    detail.Quantity = invoice.Quantity ?? 0;
                    detail.BonusQuantity = invoice.BonusQuantity;
                    detail.ItemId = invoice.ItemId;
                    detail.ItemName = _itemService.GetAll().AsQueryable().Where(w => w.BaseId == invoice.ItemId)
                        .Select(e => e.NameArab).FirstOrDefault();
                    detail.Price = invoice.Price ?? 0;
                    detail.Value = invoice.Value ?? 0;
                    detail.Serial = invoice.Serial;
                    detail.Remarks = invoice.Remarks;
                    detail.ItemPackageId = invoice.ItemPackageId; //-------> fuck area
                    detail.PackageName = _packageService.GetAll().AsQueryable().Where(w => w.BaseId == invoice.ItemPackage.PackageId)
                        .Select(e => e.NameArab).FirstOrDefault(); //-------> fuck area
                    detail.TotalValue = invoice.TotalValue;
                    detail.DiscountValue = invoice.DiscountValue;
                    detail.AddedDiscountValue = invoice.AddedDiscountValue;
                    detail.TotalPrice = invoice.TotalPrice;
                    detail.VatValue = invoice.VatValue;
                    detail.NetValue = invoice.NetValue;
                    detail.TransactionTypeName = invoice.TransactionDetailId == TransactionTypeData.StockIn
                        ? "اذن استلام"
                        : "مرتجع أ/ش";
                    detailList.Add(detail);
                }

                var userName = header.UserDesc.Split(";")[0].Split("=")[1];
                var photos = _docDetailService.GetPhotos(header.DocHeaderId.GetValueOrDefault()).ToList();

                model = new SupplierInvoiceReport
                {
                    BaseId = id,
                    ReceiptId = header.ReceiptId,
                    ReceiptTypeId = header.ReceiptTypeId,
                    Remarks = header.Remarks,
                    PurchaseOrderId = header.PurchaseOrderId,
                    Reference = header.Reference,
                    SupplierId = header.SupplierId,
                    BranchName = branchName,
                    SupplierName = _supplierService.GetAll().AsQueryable().Where(w => w.BaseId == header.SupplierId)
                        .Select(e => e.Name_Arab).FirstOrDefault(),
                    TotalValue = totalInvoice,
                    ItemCount = itemCount,
                    DocDate = header.DocDate,
                    IsDeleted = header.IsDeleted,
                  //  InvoiceDiscount = header.InvoiceDiscount,
                    PurchaseEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    SupplierInvoiceDetailList = detailList,
                    Photos = photos,
                    PrevBalance = PrevBalance !=null ? PrevBalance.currentbal : (double?)null,
                    CurrentBalance = PrevBalance != null ? Math.Round(PrevBalance.currentbal + Convert.ToDouble(header.NetValue), 2) : (double?)null,
                    PaidBalance =PaidBalance !=null ? PaidBalance.TotalValue.GetValueOrDefault() : (double?)null,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2
                };
            }

            return View(model);
        }
        public IActionResult DownloadFile(int id)
        {
            var photo = _docDetailService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            return File(photo?.Doc, "image/jpg", photo?.FileName);
        }
    }
}