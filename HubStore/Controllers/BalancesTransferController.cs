using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HubStore.Controllers
{
    [Authorize]
    public class BalancesTransferController : Controller
    {

        private readonly IRequestDefService _requestDefService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IClientClaimHeaderService _clientClaimHeaderService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;

        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;
        private readonly ISupplierClaimDetailService _supplierClaimDetailService;
        private readonly ISellOrderDetailsService _sellOrderDetailsService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IClientInvoiceDetailService _clientInvoiceDetailService;
        private readonly IClientClaimDetailService _clientClaimDetailService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IRequestService _requestService;

        private readonly IBranchService _branchService;


        public BalancesTransferController(IRequestDefService requestDefService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IStockInHeaderService stockInHeaderService, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService, ISupplierClaimHeaderService supplierClaimHeaderService, ISellOrderHeaderService sellOrderHeaderService, IStockOutReturnHeaderService stockOutReturnHeaderService, IStockOutHeaderService stockOutHeaderService, IClientInvoiceHeaderService clientInvoiceHeaderService, IClientClaimHeaderService clientClaimHeaderService, IStockInReturnHeaderService stockInReturnHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IStockInDetailService stockInDetailService, ISupplierInvoiceDetailService supplierInvoiceDetailService, IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService, ISupplierClaimDetailService supplierClaimDetailService, ISellOrderDetailsService sellOrderDetailsService, IStockOutReturnDetailService stockOutReturnDetailService, IStockOutDetailService stockOutDetailService, IClientInvoiceDetailService clientInvoiceDetailService, IClientClaimDetailService clientClaimDetailService, IStockInReturnDetailService stockInReturnDetailService, IRequestService requestService, IBranchService branchService)
        {
            _branchService = branchService;
            _requestDefService = requestDefService;
            _requestService = requestService;

            //Headers
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _stockInHeaderService = stockInHeaderService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _stockOutHeaderService = stockOutHeaderService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientClaimHeaderService = clientClaimHeaderService;
            _stockInReturnHeaderService = stockInReturnHeaderService;

            //Details
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _stockInDetailService = stockInDetailService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _supplierClaimDetailService = supplierClaimDetailService;
            _sellOrderDetailsService = sellOrderDetailsService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
            _stockOutDetailService = stockOutDetailService;
            _clientInvoiceDetailService = clientInvoiceDetailService;
            _clientClaimDetailService = clientClaimDetailService;
            _stockInReturnDetailService = stockInReturnDetailService;

        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var model = new BalancesTransferDto();
            model.ApproveDefs = GetApproveDefs();
            return View(model);
        }


        public List<ApproveDefDto> GetApproveDefs()
        {
            var finalList = new List<ApproveDefDto>();
            var finalList2 = new List<ApproveDefDto>();
            var list = Helpers.Helpers.GetApproveDefs();

            foreach (var item in list)
            {
                if (item.Id == 2)
                {
                    item.ApprovName = "اذن استلام";
                    finalList.Add(item);

                }
                else if (item.Id == 11)
                {
                    item.ApprovName = "مرتجع اذن استلام";
                    finalList.Add(item);
                }
                else if (item.Id == 7)
                {
                    item.ApprovName = " اذن صرف";
                    finalList.Add(item);
                }

                else if (item.Id == 8)
                {
                    item.ApprovName = "مرتجع اذن صرف";
                    finalList.Add(item);
                }

                else if (item.Id == 9)
                {
                    item.ApprovName = "فاتورة بيع";
                    finalList.Add(item);
                }

                else if (item.Id == 3)
                {
                    item.ApprovName = "فاتورة شراء";
                    finalList.Add(item);
                }

                else if (item.Id == 5)
                {
                    item.ApprovName = "مطالبة مورد";
                    finalList.Add(item);
                }

                else if (item.Id == 10)
                {
                    item.ApprovName = "مطالبة عميل";
                    finalList.Add(item);
                }


                else
                    continue;
            }

            finalList2.Insert(0, finalList.Where(x => x.Id == 2).FirstOrDefault());
            finalList2.Insert(1, finalList.Where(x => x.Id == 11).FirstOrDefault());
            finalList2.Insert(2, finalList.Where(x => x.Id == 7).FirstOrDefault());
            finalList2.Insert(3, finalList.Where(x => x.Id == 8).FirstOrDefault());
            finalList2.Insert(4, finalList.Where(x => x.Id == 3).FirstOrDefault());
            finalList2.Insert(5, finalList.Where(x => x.Id == 9).FirstOrDefault());
            finalList2.Insert(6, finalList.Where(x => x.Id == 5).FirstOrDefault());
            finalList2.Insert(7, finalList.Where(x => x.Id == 10).FirstOrDefault());

            return finalList2;
        }

        public IActionResult ReadHeaders(DataSourceLoadOptions loadOptions, int ApproveDefId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(GetHeaders(ApproveDefId), loadOptions);
            return Json(data);
        }
        public IActionResult ReadHeaderDetails(DataSourceLoadOptions loadOptions, int ApproveDefId, int headerId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var model = new BalancesTransferDto();
            // var data = DataSourceLoader.Load(GetHeaderDetails(transactionTypeId,headerId), loadOptions);
            model.BalanceDetailList = GetHeaderDetails(ApproveDefId, headerId);
            return View("Details", model);
        }

        public List<BalanceHeaderDto> GetHeaders(int ApproveDefId)
        {

            var list = new List<BalanceHeaderDto>();
            switch (ApproveDefId)
            {
                case 1:
                    {
                        list = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = po.BaseId,
                                    BranchId = po.BranchId,
                                    DocDate = po.DocDate,
                                    EntryDate = po.EntryDate,
                                    NetValue = po.NetValue,
                                    RemarksArab = po.RemarksArab,
                                    TotalAddedDiscount = po.TotalAddedDiscount,
                                    TotalMainDiscount = po.TotalAddedDiscount,
                                    TotalPrice = po.TotalPrice,
                                    TotalValue = po.TotalValue,
                                    VatValue = po.VatValue,
                                    ApproveDefId = 1,
                                    ApproveDefName = "امر شراء",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 2:
                    {
                        list = (from stockIn in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = stockIn.BaseId,
                                    BranchId = stockIn.BranchId,
                                    DocDate = stockIn.DocDate,
                                    EntryDate = stockIn.EntryDate.GetValueOrDefault(),
                                    NetValue = stockIn.NetValue,
                                    RemarksArab = stockIn.Notes,
                                    TotalAddedDiscount = stockIn.TotalAddedDiscount,
                                    TotalMainDiscount = stockIn.TotalAddedDiscount,
                                    TotalPrice = stockIn.TotalPrice,
                                    TotalValue = stockIn.TotalValue,
                                    VatValue = stockIn.VatValue,
                                    ApproveDefId = 2,
                                    ApproveDefName = "اذن إستلام",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 3:
                    {
                        list = (from supInvoice in _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on supInvoice.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = supInvoice.BaseId,
                                    BranchId = supInvoice.BranchId,
                                    DocDate = supInvoice.DocDate,
                                    EntryDate = supInvoice.EntryDate.GetValueOrDefault(),
                                    NetValue = supInvoice.NetValue,
                                    RemarksArab = supInvoice.Remarks,
                                    TotalAddedDiscount = supInvoice.TotalAddedDiscount,
                                    TotalMainDiscount = supInvoice.TotalAddedDiscount,
                                    TotalPrice = supInvoice.TotalPrice,
                                    TotalValue = supInvoice.TotalValue,
                                    VatValue = supInvoice.VatValue,
                                    ApproveDefId = 3,
                                    ApproveDefName = "فاتورة مورد",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 4:
                    {
                        list = (from poReturn in _purchaseOrderReturnHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on poReturn.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = poReturn.BaseId,
                                    BranchId = poReturn.BranchId,
                                    DocDate = poReturn.DocDate,
                                    EntryDate = poReturn.EntryDate.GetValueOrDefault(),
                                    NetValue = poReturn.NetValue,
                                    RemarksArab = poReturn.Remarks,
                                    TotalAddedDiscount = poReturn.TotalAddedDiscount,
                                    TotalMainDiscount = poReturn.TotalAddedDiscount,
                                    TotalPrice = poReturn.TotalPrice,
                                    TotalValue = poReturn.TotalValue,
                                    VatValue = poReturn.VatValue,
                                    ApproveDefId = 4,
                                    ApproveDefName = "مرتجع امر شراء",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 5:
                    {
                        list = _supplierClaimHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut ==0).Select(model => new BalanceHeaderDto
                        {
                            BaseId = model.BaseId,
                            BranchId = 0,
                            DocDate = model.DocDate,
                            EntryDate = model.EntryDate,
                            NetValue = model.TotalAfterDeduction.GetValueOrDefault(),
                            RemarksArab = model.Notes,
                            //TotalAddedDiscount = model.TotalAddedDiscount,
                            TotalMainDiscount = model.DeductionTotal.GetValueOrDefault(),
                            //TotalPrice = model.TotalPrice,
                            //TotalValue = model.TotalValue,
                            //VatValue = model.VatValue,
                            ApproveDefId = 5,
                            ApproveDefName = "مطالبة مورد",
                            BranchName = "غير متوفر"
                        }).ToList();
                        break;
                    }
                case 6:
                    {
                        list = (from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on sellOrder.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = sellOrder.BaseId,
                                    BranchId = sellOrder.BranchId.GetValueOrDefault(),
                                    DocDate = sellOrder.DocDate,
                                    EntryDate = sellOrder.EntryDate,
                                    NetValue = sellOrder.NetValue,
                                    RemarksArab = sellOrder.Notes,
                                    TotalAddedDiscount = sellOrder.TotalAddedDiscount,
                                    TotalMainDiscount = sellOrder.TotalAddedDiscount,
                                    TotalPrice = sellOrder.TotalPrice,
                                    TotalValue = sellOrder.TotalValue,
                                    VatValue = sellOrder.VatValue,
                                    ApproveDefId = 6,
                                    ApproveDefName = "امر توريد",
                                    BranchName = sellOrder.BranchId == null ? "غير متوفر" : branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 7:
                    {
                        list = (from stockOut in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on stockOut.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = stockOut.BaseId,
                                    BranchId = stockOut.BranchId,
                                    DocDate = stockOut.DocDate,
                                    EntryDate = stockOut.EntryDate.GetValueOrDefault(),
                                    NetValue = stockOut.NetValue,
                                    RemarksArab = stockOut.Notes,
                                    TotalAddedDiscount = stockOut.TotalAddedDiscount,
                                    TotalMainDiscount = stockOut.TotalAddedDiscount,
                                    TotalPrice = stockOut.TotalPrice,
                                    TotalValue = stockOut.TotalValue,
                                    VatValue = stockOut.VatValue,
                                    ApproveDefId = 7,
                                    ApproveDefName = "اذن صرف",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 8:
                    {
                        list = (from stockOutReturn in _stockOutReturnHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on stockOutReturn.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = stockOutReturn.BaseId,
                                    BranchId = stockOutReturn.BranchId,
                                    DocDate = stockOutReturn.DocDate,
                                    EntryDate = stockOutReturn.EntryDate.GetValueOrDefault(),
                                    NetValue = stockOutReturn.NetValue,
                                    RemarksArab = stockOutReturn.Notes,
                                    TotalAddedDiscount = stockOutReturn.TotalAddedDiscount,
                                    TotalMainDiscount = stockOutReturn.TotalAddedDiscount,
                                    TotalPrice = stockOutReturn.TotalPrice,
                                    TotalValue = stockOutReturn.TotalValue,
                                    VatValue = stockOutReturn.VatValue,
                                    ApproveDefId = 8,
                                    ApproveDefName = "مرتجع اذن صرف",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                case 9:
                    {
                        list = (from clientInvoice in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                select new BalanceHeaderDto
                                {
                                    BaseId = clientInvoice.BaseId,
                                    BranchId = 0,
                                    DocDate = clientInvoice.DocDate,
                                    EntryDate = clientInvoice.EntryDate.GetValueOrDefault(),
                                    NetValue = clientInvoice.NetValue,
                                    RemarksArab = clientInvoice.Notes,
                                    TotalAddedDiscount = clientInvoice.TotalAddedDiscount,
                                    TotalMainDiscount = clientInvoice.TotalAddedDiscount,
                                    TotalPrice = clientInvoice.TotalPrice,
                                    TotalValue = clientInvoice.TotalValue,
                                    VatValue = clientInvoice.VatValue,
                                    ApproveDefId = 9,
                                    ApproveDefName = "فاتورة عميل",
                                    BranchName = "غير متوفر"
                                }).ToList();
                        break;
                    }
                case 10:
                    {
                        list = _clientClaimHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut ==0).Select(model => new BalanceHeaderDto
                        {
                            BaseId = model.BaseId,
                            BranchId = 0,
                            DocDate = model.DocDate,
                            EntryDate = model.EntryDate,
                            NetValue = model.TotalAfterDeduction.GetValueOrDefault(),
                            RemarksArab = model.Notes,
                            //TotalAddedDiscount = model.TotalAddedDiscount,
                            TotalMainDiscount = model.DeductionTotal.GetValueOrDefault(),
                            //TotalPrice = model.TotalPrice,
                            //TotalValue = model.TotalValue,
                            //VatValue = model.VatValue,
                            ApproveDefId = 10,
                            ApproveDefName = "مطالبة عميل",
                            BranchName = "غير متوفر"
                        }).ToList();
                        break;
                    }
                case 11:
                    {
                        list = (from stockInReturn in _stockInReturnHeaderService.GetAll().AsQueryable().Where(x => x.JournalIdOut == 0)
                                join branch in _branchService.GetAll().AsQueryable() on stockInReturn.BranchId equals branch.BaseId
                                select new BalanceHeaderDto
                                {
                                    BaseId = stockInReturn.BaseId,
                                    BranchId = stockInReturn.BranchId,
                                    DocDate = stockInReturn.DocDate,
                                    EntryDate = stockInReturn.EntryDate.GetValueOrDefault(),
                                    NetValue = stockInReturn.NetValue,
                                    RemarksArab = stockInReturn.Notes,
                                    TotalAddedDiscount = stockInReturn.TotalAddedDiscount,
                                    TotalMainDiscount = stockInReturn.TotalAddedDiscount,
                                    TotalPrice = stockInReturn.TotalPrice,
                                    TotalValue = stockInReturn.TotalValue,
                                    VatValue = stockInReturn.VatValue,
                                    ApproveDefId = 11,
                                    ApproveDefName = "مرتجع اذن استلام",
                                    BranchName = branch.Name_Arab
                                }).ToList();
                        break;
                    }
                default:
                    {
                        list = new List<BalanceHeaderDto>();
                    }
                    break;
            }
            return list;
        }

        public List<BalanceDetailDto> GetHeaderDetails(int ApproveDefId, int headerId)
        {

            var list = new List<BalanceDetailDto>();
            switch (ApproveDefId)
            {
                case 1:
                    {
                        list = _purchaseOrderDetailsService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.PurchaseOrderId,
                            AddedDiscount = model.AddedDiscountValue.GetValueOrDefault(),
                            MainDiscount = model.MainDiscountValue.GetValueOrDefault(),
                            NetValue = model.NetValue.GetValueOrDefault(),
                            Price = model.Price,
                            Quantity = model.Quantity,
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue.GetValueOrDefault(),
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 2:
                    {
                        list = _stockInDetailService.GetAll().AsQueryable().Where(x => x.StockInId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.StockInId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.Price,
                            Quantity = model.QuantityReceived.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 3:
                    {
                        list = _supplierInvoiceDetailService.GetAll().AsQueryable().Where(x => x.InvoiceHeaderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.InvoiceHeaderId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.ConsumerPrice,
                            Quantity = model.Quantity.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 4:
                    {
                        list = _purchaseOrderReturnDetailService.GetAll().AsQueryable().Where(x => x.PoReturnId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.PoReturnId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.ConsumerPrice,
                            Quantity = model.Quantity.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 5:
                    {
                        list = _supplierClaimDetailService.GetAll().Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.SupplierClaimId,
                            // AddedDiscount = model.AddedDiscountValue,
                            //  MainDiscount = model.MainDiscountValue.GetValueOrDefault(),
                            //    NetValue = model.NetValue.GetValueOrDefault(),
                            // Price = model.Price,
                            Quantity = model.ItemsCount.GetValueOrDefault(),
                            // TotalPrice = model.TotalPrice,
                            TotalValue = model.ItemsValue.GetValueOrDefault(),
                            //  VatValue = model.VatValue.GetValueOrDefault(),
                            // ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 6:
                    {
                        list = _sellOrderDetailsService.GetAll().AsQueryable().Where(x => x.SellOrderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.SellOrderId,
                            AddedDiscount = model.AddedDiscountValue.GetValueOrDefault(),
                            MainDiscount = model.MainDiscountValue.GetValueOrDefault(),
                            NetValue = model.NetValue.GetValueOrDefault(),
                            Price = model.Price,
                            Quantity = model.Quantity,
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue.GetValueOrDefault(),
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 7:
                    {
                        list = _stockOutDetailService.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.StockOutHeaderId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.MainDiscountValue,
                            NetValue = model.NetValue,
                            Price = model.Price,
                            Quantity = model.Quantity,
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 8:
                    {
                        list = _stockOutReturnDetailService.GetAll().AsQueryable().Where(x => x.StockOutReturnHeaderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.StockOutReturnHeaderId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.Price,
                            Quantity = model.Quantity.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 9:
                    {
                        list = _clientInvoiceDetailService.GetAll().AsQueryable().Where(x => x.ClientInvoiceHeaderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.ClientInvoiceHeaderId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.ConsumerPrice,
                            Quantity = model.Quantity.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue.GetValueOrDefault(),
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 10:
                    {
                        list = _clientClaimDetailService.GetAll().Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.ClientClaimId,
                            // AddedDiscount = model.AddedDiscountValue,
                            // MainDiscount = model.MainDiscountValue,
                            // NetValue = model.NetValue.GetValueOrDefault(),
                            //Price = model.P,
                            Quantity = model.ItemsCount.GetValueOrDefault(),
                            // TotalPrice = model.TotalPrice,
                            TotalValue = model.ItemsValue.GetValueOrDefault(),
                            //VatValue = model.VatValue.GetValueOrDefault(),
                            //ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                case 11:
                    {
                        list = _stockInReturnDetailService.GetAll().AsQueryable().Where(x => x.StockInReturnHeaderId == headerId).Select(model => new BalanceDetailDto
                        {
                            BaseId = model.BaseId,
                            HeaderId = model.StockInReturnHeaderId,
                            AddedDiscount = model.AddedDiscountValue,
                            MainDiscount = model.DiscountValue,
                            NetValue = model.NetValue,
                            Price = model.Price,
                            Quantity = model.Quantity.GetValueOrDefault(),
                            TotalPrice = model.TotalPrice,
                            TotalValue = model.TotalValue,
                            VatValue = model.VatValue,
                            ItemId = model.ItemId
                        }).ToList();
                        break;
                    }
                default:
                    {
                        list = new List<BalanceDetailDto>();
                    }
                    break;
            }
            return list;

        }

        public IActionResult BalanceTransferProcess(int ApproveDefId, int headerId)
        {
            var successModel = new SuccessMessageDto();
            var transferResponse = _requestService.Request_BalanceTransfer(ApproveDefId, headerId);
            if (transferResponse.ErrorMsg == null)
            {
                successModel = UpdateHeader(transferResponse);
            }
            else {
                successModel.Message = transferResponse.ErrorMsg;
                successModel.Success = false;
            }

            return Json(successModel);
        }
            public SuccessMessageDto UpdateHeader(BalanceTransferRequest model)
            {
                var response = new SuccessMessageDto();
                switch (model.ApproveDefnetionId)
                {
                    case 1:
                        {
                            var PoInDb = _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (PoInDb != null && model.JOURNALIDOUT > 0)
                            {
                                PoInDb.JournalIdOut = model.JOURNALIDOUT;
                                _purchaseOrderHeaderService.Update(PoInDb);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لأمر الشراء بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 2:
                        {
                            var stockInDb = _stockInHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (stockInDb != null && model.JOURNALIDOUT > 0)
                            {
                                stockInDb.JournalIdOut = model.JOURNALIDOUT;
                                _stockInHeaderService.Update(stockInDb);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لأذن الإستلام بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 3:
                        {
                            var supplierInvoiceDb = _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (supplierInvoiceDb != null && model.JOURNALIDOUT > 0)
                            {
                                supplierInvoiceDb.JournalIdOut = model.JOURNALIDOUT;
                                _supplierInvoiceHeaderService.Update(supplierInvoiceDb);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لفاتورة المورد بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 4:
                        {
                            var poReturn = _purchaseOrderReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (poReturn != null && model.JOURNALIDOUT > 0)
                            {
                                poReturn.JournalIdOut = model.JOURNALIDOUT;
                                _purchaseOrderReturnHeaderService.Update(poReturn);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لمرتجع امر الشراء بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 5:
                        {
                            var supplierClaim = _supplierClaimHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (supplierClaim != null && model.JOURNALIDOUT > 0)
                            {
                                supplierClaim.JournalIdOut = model.JOURNALIDOUT;
                                _supplierClaimHeaderService.Update(supplierClaim);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لمطالبة المورد بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 6:
                        {
                            var sellOrder = _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (sellOrder != null && model.JOURNALIDOUT > 0)
                            {
                                sellOrder.JournalIdOut = model.JOURNALIDOUT;
                                _sellOrderHeaderService.Update(sellOrder);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لأمر التوريد بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 7:
                        {
                            var stockOut = _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (stockOut != null && model.JOURNALIDOUT > 0)
                            {
                                stockOut.JournalIdOut = model.JOURNALIDOUT;
                                _stockOutHeaderService.Update(stockOut);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لأذن الصرف بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 8:
                        {
                            var stockOutReturn = _stockOutReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (stockOutReturn != null && model.JOURNALIDOUT > 0)
                            {
                                stockOutReturn.JournalIdOut = model.JOURNALIDOUT;
                                _stockOutReturnHeaderService.Update(stockOutReturn);
                                response.Success = true;
                                response.Message = " تم ترحيل القيد لمرتجع اذن الصرف بنجاح و رقم القيد   " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 9:
                        {
                            var clientInvoice = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (clientInvoice != null && model.JOURNALIDOUT > 0)
                            {
                                clientInvoice.JournalIdOut = model.JOURNALIDOUT;
                                _clientInvoiceHeaderService.Update(clientInvoice);
                                response.Success = true;
                                response.Message = "تم ترحيل القيد لفاتورة العميل بنجاح و رقم القيد   " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 10:
                        {

                            var clientClaim = _clientClaimHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (clientClaim != null && model.JOURNALIDOUT > 0)
                            {
                                clientClaim.JournalIdOut = model.JOURNALIDOUT;
                                _clientClaimHeaderService.Update(clientClaim);
                                response.Success = true;
                                response.Message = "تم ترحيل القيد لمطالبة العميل بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    case 11:
                        {
                            var stockInReturn = _stockInReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == model.HeaderId).FirstOrDefault();
                            if (stockInReturn != null && model.JOURNALIDOUT > 0)
                            {
                                stockInReturn.JournalIdOut = model.JOURNALIDOUT;
                                _stockInReturnHeaderService.Update(stockInReturn);
                                response.Success = true;
                                response.Message = "تم ترحيل القيد لمرتجع اذن الإستلام بنجاح و رقم القيد  " + model.JOURNALIDOUT;
                            }
                            else
                            {
                                response.Success = false;
                                response.Message = "نأسف لقد حدث خطأ اثناء عملية الترحيل";
                            }
                            break;
                        }
                    default:
                        {
                            response.Success = false;
                            response.Message = "نأسف لقد حدث خطأ";
                        }
                        break;
                }
                return response;

            }
        }
    }