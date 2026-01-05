using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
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
    public class SupplierClaimReportController : Controller
    {
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ISupplierClaimDetailService _supplierClaimDetailService;
        private readonly ISupplierService _supplierService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly ISupplierClaimContentService _supplierClaimContentService;
        private readonly IDocDetailService _docDetailService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;

        public SupplierClaimReportController(ISupplierClaimHeaderService supplierClaimHeaderService, ISupplierClaimDetailService supplierClaimDetailService, ISupplierService supplierService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IBranchService branchService, IPurchaseOrderHeaderService purchaseOrderHeaderService, ISupplierClaimContentService supplierClaimContentService, IDocDetailService docDetailService , ISupplierInvoiceHeaderService supplierInvoiceHeaderService , IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService , IStockInReturnHeaderService stockInReturnHeaderService)
        {
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _supplierClaimDetailService = supplierClaimDetailService;
            _supplierService = supplierService;
            _itemService = itemService;
            _packageService = packageService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _supplierClaimContentService = supplierClaimContentService;
            _docDetailService = docDetailService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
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
            var data = DataSourceLoader.Load(_supplierClaimHeaderService.GetSupplierClaimHeaderInDetail().OrderByDescending(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new SupplierClaimReport(); // Base Model

            var detailList = new List<SupplierClaimDetailDto>(); // Model List Of Details

            var header = _supplierClaimHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // Invoice Header
            var returnDetailList = _supplierClaimDetailService.GetAll().AsQueryable()
                .Where(x => x.SupplierClaimId == id).ToList(); // Invoice Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();

            var poIdList = _supplierClaimDetailService.GetAll().AsQueryable().Where(x => x.SupplierClaimId == id)
                .Select(s => s.PurchaseOrderId).Distinct().ToList();
            var poReceiptIdList = _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => poIdList.Any(r => x.BaseId == r)).Select(x=>x.ReceiptId).Distinct().ToList();

            var poIdString = string.Join(",", poReceiptIdList);

            var poId = _supplierClaimDetailService.GetAll().AsQueryable().Where(x => x.BaseId == id)
                .Select(s => s.PurchaseOrderId).FirstOrDefault();

            var branchId = _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == poId).Select(s => s.BranchId).FirstOrDefault();
            var branchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == branchId)
                .Select(s => s.Name_Arab).FirstOrDefault();



            var invoiceSupplierClaim =
                (from claim in returnDetailList.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 1)
                from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x=>x.BaseId == claim.PurchaseOrderId).DefaultIfEmpty()
                from invoice in _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x=>x.BaseId == claim.DocId).DefaultIfEmpty()
                from branch in _branchService.GetAll().AsQueryable().Where(x=>x.BaseId == invoice.BranchId).DefaultIfEmpty()
                select new InvoiceSupplierClaimVm
                {
                    DocType = claim.SupplierClaimDocTypeId,
                    InvoiceId = invoice.ReceiptId,
                    PurchaseOrderId = po.ReceiptId,
                    ItemCount = claim.ItemsCount,
                    TotalValue = claim.ItemsValue,
                    Reference = claim.Remarks,
                    BranchId = invoice.BranchId,
                    BranchName = branch.Name_Arab
                }).ToList();

            var returnSupplierClaimVm =
               (from claim in returnDetailList.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 2)
               from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.PurchaseOrderId).DefaultIfEmpty()
               from poReturn in _purchaseOrderReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.DocId).DefaultIfEmpty()
               from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == poReturn.BranchId).DefaultIfEmpty()
                select new ReturnSupplierClaimVm
                {
                    DocType = claim.SupplierClaimDocTypeId,
                    ReturnId = claim.DocId,
                    PurchaseOrderId = po.ReceiptId,
                    ItemCount = claim.ItemsCount,
                    TotalValue = claim.ItemsValue,
                    Reference = claim.Remarks,
                    BranchId = poReturn.BranchId,
                    BranchName = branch.Name_Arab
                }).ToList();

            var ReturnStockSupplierClaimVm =
               (from claim in returnDetailList.Where(w => w.ContentTypeId == null && w.SupplierClaimDocTypeId == 3)
               from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.PurchaseOrderId).DefaultIfEmpty()
               from soReturn in _stockInReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.DocId).DefaultIfEmpty()
               from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == soReturn.BranchId).DefaultIfEmpty()
                select new ReturnSupplierClaimVm
              {
                  DocType = claim.SupplierClaimDocTypeId,
                  ReturnId = soReturn.ReceiptId,
                  PurchaseOrderId = po.ReceiptId,
                  ItemCount = claim.ItemsCount,
                  TotalValue = claim.ItemsValue,
                  Reference = claim.Remarks,
                  BranchId = soReturn.BranchId,
                  BranchName = branch.Name_Arab
                }).ToList();

            var contentDetail = returnDetailList.Where(w => w.ContentTypeId != null).Select(x => new SupplierClaimContent()
            {
                BaseId = Convert.ToInt32(x.ContentTypeId),
                DefaultValue = x.ContentValue
            }).ToList();

            var claimContents = from supplierClaimDetail in _supplierClaimContentService.GetAll().AsEnumerable()
                                join claimDetail in contentDetail on supplierClaimDetail.BaseId equals claimDetail.BaseId into claimDetailList
                                from claimDetail in claimDetailList.DefaultIfEmpty()
                                select new SupplierClaimContent()
                                {
                                    BaseId = Convert.ToInt32(supplierClaimDetail.BaseId),
                                    NameArab = supplierClaimDetail.NameArab,
                                    DefaultValue = claimDetail == null ? 0 : claimDetail.DefaultValue
                                };

            if (header != null)
            {
                var photos = _docDetailService.GetPhotos(header.DocHeaderId.GetValueOrDefault()).ToList();
                var userName = header.UserDesc.Split(";")[0].Split("=")[1];
                model = new SupplierClaimReport
                {
                    BaseId = id,
                    Remarks = header.Remarks,
                    SupplierId = header.SupplierId,
                    BranchId = branchId,
                    BranchName = branchName,
                    PurchaseOrderIdString = poIdString,
                    SupplierName = _supplierService.GetAll().AsQueryable().Where(w => w.BaseId == header.SupplierId)
                        .Select(e => e.Name_Arab).FirstOrDefault(),
                    DocDate = header.DocDate,
                    PurchaseEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    DeductionTotal = header.DeductionTotal,
                    IsClosed = header.IsClosed,
                    InvoiceTotal = header.InvoiceTotal,
                    ReturnTotal = header.ReturnTotal,
                    TotalAfterDeduction = header.TotalAfterDeduction,
                    SupplierClaimContents = claimContents.ToList(),
                    InvoiceSupplierClaimVm = invoiceSupplierClaim,
                    ReturnSupplierClaimVm = returnSupplierClaimVm,
                    ReturnStockSupplierClaimVm = ReturnStockSupplierClaimVm,
                    ReturnStockTotal = header.ReturnStockTotal,
                    Photos = photos,
                    ShowCompanyInfo = _branchService.GetID(branchId)?.BranchClassificationId != 2
                };
            }

            return View(model);
        }


        public IActionResult DownloadFile(int id)
        {
            var photo = _docDetailService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            return File(photo?.Doc, "image/jpg", photo?.FileName);
        }

        [HttpPost]
        public IActionResult Close(int id)
        {
            var header = _supplierClaimHeaderService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (header != null)
            {
                try
                {
                    header.IsClosed = true;
                    _supplierClaimHeaderService.Update(header);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "عفواً حدث خطأ أثناء الإغلاق" });
                }
            }

            return Json(new { success = true, message = "تم إغلاق المطالبة بنجاح" });
        }
    }
}