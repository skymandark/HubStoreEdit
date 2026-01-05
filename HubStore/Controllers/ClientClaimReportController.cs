using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class ClientClaimReportController : Controller
    {
        private readonly IClientClaimHeaderService _clientClaimHeaderService;
        private readonly IClientClaimDetailService _clientClaimDetailService;
        private readonly IClientService _clientService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IBranchService _branchService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IClientClaimContentService _clientClaimContentService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;

        public ClientClaimReportController(IClientClaimHeaderService clientClaimHeaderService, IClientClaimDetailService clientClaimDetailService, IClientService clientService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IBranchService branchService, ISellOrderHeaderService sellOrderHeaderService, IClientClaimContentService clientClaimContentService , IClientInvoiceHeaderService clientInvoiceHeaderService , IStockOutReturnHeaderService stockOutReturnHeaderService)
        {
            _clientClaimHeaderService = clientClaimHeaderService;
            _clientClaimDetailService = clientClaimDetailService;
            _clientService = clientService;
            _itemService = itemService;
            _packageService = packageService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _clientClaimContentService = clientClaimContentService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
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
            var data = DataSourceLoader.Load(_clientClaimHeaderService.GetClientClaimHeaderInDetail().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var model = new ClientClaimReportVm(); // Base Model

            var detailList = new List<ClientClaimDetailDto>(); // Model List Of Details

            var header = _clientClaimHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id); // Invoice Header
            var returnDetailList = _clientClaimDetailService.GetAll().AsQueryable()
                .Where(x => x.ClientClaimId == id).ToList(); // Invoice Detail

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();


            var soIdList = _clientClaimDetailService.GetAll().AsQueryable().Where(x => x.ClientClaimId == id)
                .Select(s => s.SellOrderId).Distinct().ToList();

            var soReceiptIdList = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => soIdList.Any(r => x.BaseId == r)).Select(x => x.ReceiptId).Distinct().ToList();
            var soIdString = string.Join(",", soReceiptIdList);


            var soId = _clientClaimDetailService.GetAll().AsQueryable().Where(x => x.BaseId == id)
                .Select(s => s.SellOrderId).FirstOrDefault();

            var branchId = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == soId).Select(s => s.BranchId).FirstOrDefault();
            var branchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == branchId)
                .Select(s => s.Name_Arab).FirstOrDefault();


            var invoiceClientClaim =
               (from claim in returnDetailList.Where(w => w.ContentTypeId == null && w.TransactionTypeId == 8)
               from so in _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.SellOrderId).DefaultIfEmpty()
               from invoice in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.DocId).DefaultIfEmpty()
               from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == invoice.BranchId).DefaultIfEmpty()
               select new InvoiceClientClaimVm
                {
                    DocType = claim.TransactionTypeId,
                    InvoiceId = invoice.ReceiptId,
                    SellOrderId = so.ReceiptId,
                    ItemCount = claim.ItemsCount,
                    TotalValue = claim.ItemsValue,
                    Reference = claim.Remarks,
                    BranchId = invoice.BranchId,
                    BranchName = branch.Name_Arab
               }).ToList();

            var returnClientClaimVm =
               (from claim in returnDetailList.Where(w => w.ContentTypeId == null && w.TransactionTypeId == 9)
               from so in _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.SellOrderId).DefaultIfEmpty()
               from soReturn in _stockOutReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == claim.DocId).DefaultIfEmpty()
               from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == soReturn.BranchId).DefaultIfEmpty()
                select new ReturnClientClaimVm()
                {
                    DocType = claim.TransactionTypeId,
                    ReturnId = soReturn.ReceiptId,
                    SellOrderId = so.ReceiptId,
                    ItemCount = claim.ItemsCount,
                    TotalValue = claim.ItemsValue,
                    Reference = claim.Remarks,
                    BranchId = soReturn.BranchId,
                    BranchName = branch.Name_Arab
                }).ToList();


            var contentDetail = returnDetailList.Where(w => w.ContentTypeId != null).Select(x => new ClientClaimContent()
            {
                BaseId = Convert.ToInt32(x.ContentTypeId),
                DefaultValue = x.ContentValue
            }).ToList();

            var claimContents = from clientClaimDetail in _clientClaimContentService.GetAll().AsEnumerable()
                                join claimDetail in contentDetail on clientClaimDetail.BaseId equals claimDetail.BaseId into claimDetailList
                                from claimDetail in claimDetailList.DefaultIfEmpty()
                                select new ClientClaimContent()
                                {
                                    BaseId = Convert.ToInt32(clientClaimDetail.BaseId),
                                    NameArab = clientClaimDetail.NameArab,
                                    DefaultValue = claimDetail == null ? 0 : claimDetail.DefaultValue
                                };

            if (header != null)
            {
                var userName = header.UserDesc.Split(";")[0].Split("=")[1];

                model = new ClientClaimReportVm
                {
                    BaseId = id,
                    Remarks = header.Remarks,
                    ClientId = header.ClientId,
                    BranchId = branchId,
                    BranchName = branchName,
                    SellOrderIdString = soIdString,
                    ClientName = _clientService.GetAll().AsQueryable().Where(w => w.BaseId == header.ClientId)
                        .Select(e => e.NameArab).FirstOrDefault(),
                    DocDate = header.DocDate,
                    SellEmployee = userName,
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
                    ClientClaimContents = claimContents.ToList(),
                    InvoiceClientClaimVm = invoiceClientClaim,
                    ReturnClientClaimVm = returnClientClaimVm,
                    ShowCompanyInfo = _branchService.GetID(branchId.GetValueOrDefault())?.BranchClassificationId != 2
                };
            }

            return View(model);
        }


        [HttpPost]
        public IActionResult Close(int id)
        {
            var header = _clientClaimHeaderService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (header != null)
            {
                try
                {
                    header.IsClosed = true;
                    _clientClaimHeaderService.Update(header);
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