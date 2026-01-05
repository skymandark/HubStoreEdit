using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;

namespace HubStore.Controllers
{

    public class ApprovalsController : Controller
    {
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IMapper _mapper;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IClientService _clientService;
        private readonly IClientInvoiceDetailService _clientInvoiceDetailService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IItemCostService _itemCostService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ICriticalLogService _criticalLogService;
        private readonly IClientClaimHeaderService _clientClaimHeaderService;
        private readonly IItemPackageService _itemPackageService;


        public ApprovalsController(IRequestService requestService, ISupplierService supplierService, IItemPackageService itemPackageService ,
            IBranchService branchService, IShipmentTypeService shipmentTypeService, IMapper mapper,
            IStockInDetailService stockInDetailService, ISupplierInvoiceDetailService supplierInvoiceDetailService,
            IPurchaseOrderHeaderService purchaseOrderHeaderService, IClientService clientService,
            IClientInvoiceDetailService clientInvoiceDetailService, ISellOrderHeaderService sellOrderHeaderService,
            IStockOutReturnDetailService stockOutReturnDetailService,
            IItemCurrentBalanceService itemCurrentBalanceService, IItemCostService itemCostService,
            IStockInReturnDetailService stockInReturnDetailService, IStockOutDetailService stockOutDetailService, IStockOutHeaderService stockOutHeaderService, ITransferOrderHeaderService transferOrderHeaderService, IStockInHeaderService stockInHeaderService, IStockInReturnHeaderService stockInReturnHeaderService, IStockOutReturnHeaderService stockOutReturnHeaderService, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, IClientInvoiceHeaderService clientInvoiceHeaderService, IClientClaimHeaderService clientClaimHeaderService, ISupplierClaimHeaderService supplierClaimHeaderService, ICriticalLogService criticalLogService)
        {
            _itemPackageService = itemPackageService;
            _clientClaimHeaderService = clientClaimHeaderService;
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _criticalLogService = criticalLogService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _stockInHeaderService = stockInHeaderService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _stockOutHeaderService = stockOutHeaderService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _itemCostService = itemCostService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _stockOutDetailService = stockOutDetailService;
            _requestService = requestService;
            _supplierService = supplierService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _mapper = mapper;
            _stockInDetailService = stockInDetailService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _clientService = clientService;
            _clientInvoiceDetailService = clientInvoiceDetailService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
        }


        public IActionResult Index()
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");

            var ApproveDefsdt = new DataTable();
            ApproveDefsdt.Columns.Add("Id");
            ApproveDefsdt.Rows.Add(Convert.ToInt32(0));
            var Steps = _requestService.Approve_GetUserApproveSteps(ApproveDefsdt, UserId);
            return View(Steps);
        }

        public IActionResult GetStepData(int Id, int ApproveDefId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            DataTable dataTable = new DataTable();
            dataTable = _requestService.Approve_GetStepData(ApproveDefId);

            if (ApproveDefId == 1) // طلب شراء
            {
                var data = (from order in dataTable.ToCollection<RequestPurchaseOrderHeaderListResultVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on order.SupplierId equals supplier.BaseId
                            join branch in _branchService.GetAll().AsQueryable() on order.BranchId equals branch.BaseId
                            join shipmentType in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals
                                shipmentType.BaseId
                            select new RequestPurchaseOrderHeaderListResultVm
                            {
                                BranchId = order.BranchId,
                                BranchStockId = order.BranchStockId,
                                ShipmentTypeId = order.ShipmentTypeId,
                                Closed = order.Closed,
                                CreditPayment = order.CreditPayment,
                                CustomerId = order.CustomerId,
                                DeliveryDate = order.DeliveryDate,
                                DocDate = order.DocDate,
                                DueDate = order.DueDate,
                                EntryDate = order.EntryDate,
                                InvoiceId = order.InvoiceId,
                                LastStatus = order.LastStatus,
                                LastStep = order.LastStep,
                                NetAfterTax = order.NetAfterTax,
                                Reference = order.Reference,
                                PaymentPeriodDays = order.PaymentPeriodDays,
                                RemarksArab = order.RemarksArab,
                                RemarksEng = order.RemarksEng,
                                RequestDefId = order.RequestDefId,
                                RequestId = order.RequestId,
                                Status = order.Status,
                                StatusId = order.StatusId,
                                Step = order.Step,
                                SupplierId = order.SupplierId,
                                TotalValue = order.TotalValue,
                                UserId = order.UserId,
                                VatPercent = order.VatPercent,
                                BranchName = branch.Name_Arab,
                                ShipmentTypeName = shipmentType.NameArab,
                                SupplierName = supplier.Name_Arab,
                                UserDesc = order.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 2) // طلب استلام
            {
                var data = (from stockIn in dataTable.ToCollection<StockInResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on stockIn.SupplierId equals supplier
                                .BaseId
                            join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                            select new StockInResultListVm
                            {
                                BranchId = stockIn.BranchId,
                                DocDate = stockIn.DocDate,
                                EntryDate = stockIn.EntryDate,
                                LastStatus = stockIn.LastStatus,
                                LastStep = stockIn.LastStep,
                                RequestDefId = stockIn.RequestDefId,
                                RequestId = stockIn.RequestId,
                                Status = stockIn.Status,
                                Step = stockIn.Step,
                                SupplierId = stockIn.SupplierId,
                                UserId = stockIn.UserId,
                                IsDeleted = stockIn.IsDeleted,
                                Notes = stockIn.Notes,
                                PurchaseOrderId = stockIn.PurchaseOrderId,
                                BranchStockId = stockIn.BranchStockId,
                                DocHeaderId = stockIn.DocHeaderId,
                                ActionType = stockIn.ActionType,
                                UserDesc = stockIn.UserDesc.Split(";")[0].Split("=")[1],
                                ActionDate = stockIn.ActionDate,
                                Hide = stockIn.Hide,
                                InvoiceIssued = stockIn.InvoiceIssued
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 13) // طلب استلام مباشر
            {
                var data = (from stockIn in dataTable.ToCollection<StockInResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on stockIn.SupplierId equals supplier
                                .BaseId
                            join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                            select new StockInResultListVm
                            {
                                BranchId = stockIn.BranchId,
                                DocDate = stockIn.DocDate,
                                EntryDate = stockIn.EntryDate,
                                LastStatus = stockIn.LastStatus,
                                LastStep = stockIn.LastStep,
                                RequestDefId = stockIn.RequestDefId,
                                RequestId = stockIn.RequestId,
                                Status = stockIn.Status,
                                Step = stockIn.Step,
                                SupplierId = stockIn.SupplierId,
                                UserId = stockIn.UserId,
                                IsDeleted = stockIn.IsDeleted,
                                Notes = stockIn.Notes,
                                PurchaseOrderId = stockIn.PurchaseOrderId,
                                BranchStockId = stockIn.BranchStockId,
                                DocHeaderId = stockIn.DocHeaderId,
                                ActionType = stockIn.ActionType,
                                UserDesc = stockIn.UserDesc?.Split(";")[0].Split("=")[1],
                                ActionDate = stockIn.ActionDate,
                                Hide = stockIn.Hide,
                                InvoiceIssued = stockIn.InvoiceIssued
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 3) // فاتورة الموردين
            {
                var data = (from invoice in dataTable.ToCollection<InvoiceResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier
                                .BaseId
                            select new InvoiceResultListVm
                            {
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                SupplierId = invoice.SupplierId,
                                UserId = invoice.UserId,
                                PurchaseOrderId = invoice.PurchaseOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                Notes = invoice.Notes,
                                ActionType = invoice.ActionType,
                                ActionDate = invoice.ActionDate,
                                DocHeaderId = invoice.DocHeaderId,
                                Hide = invoice.Hide,
                                IsDeleted = invoice.IsDeleted,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 4) // مرتجعات
            {
                var data = (from invoice in dataTable.ToCollection<InvoiceResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier
                                .BaseId
                            select new InvoiceResultListVm
                            {
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                SupplierId = invoice.SupplierId,
                                UserId = invoice.UserId,
                                PurchaseOrderId = invoice.PurchaseOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                Notes = invoice.Notes,
                                ActionType = invoice.ActionType,
                                ActionDate = invoice.ActionDate,
                                DocHeaderId = invoice.DocHeaderId,
                                Hide = invoice.Hide,
                                IsDeleted = invoice.IsDeleted,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 5) // مطالبة مورد
            {
                var data = (from claim in dataTable.ToCollection<SupplierClaimList>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on claim.SupplierId equals supplier.BaseId
                            select new SupplierClaimList
                            {
                                DocDate = claim.DocDate,
                                EntryDate = claim.EntryDate,
                                LastStatus = claim.LastStatus,
                                LastStep = claim.LastStep,
                                RequestDefId = claim.RequestDefId,
                                RequestId = claim.RequestId,
                                Status = claim.Status,
                                Step = claim.Step,
                                SupplierId = claim.SupplierId,
                                UserId = claim.UserId,
                                Remarks = claim.Remarks,
                                Notes = claim.Notes,
                                ActionType = claim.ActionType,
                                ActionDate = claim.ActionDate,
                                DocHeaderId = claim.DocHeaderId,
                                Hide = claim.Hide,
                                UserDesc = claim.UserDesc.Split(";")[0].Split("=")[1],
                                ReturnTotal = claim.ReturnTotal,
                                InvoiceTotal = claim.InvoiceTotal,
                                TotalAfterDeduction = claim.TotalAfterDeduction,
                                DeductionTotal = claim.DeductionTotal,
                                IsClosed = claim.IsClosed
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 6) // طلب امر توريد
            {
                var data = (from order in dataTable.ToCollection<SellOrderHeaderRequestReault>().ToList()
                            join Client_d in _clientService.GetAll().AsQueryable() on order.ClientId equals Client_d.BaseId
                            join shipmentType_d in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals
                                shipmentType_d.BaseId
                            join branch in _branchService.GetAll().AsQueryable() on order.BranchId equals branch.BaseId
                            select new SellOrderHeaderRequestReault
                            {
                                ShipmentTypeId = order.ShipmentTypeId,
                                Closed = order.Closed,
                                CreditPayment = order.CreditPayment,
                                DeliveryDate = order.DeliveryDate,
                                DocDate = order.DocDate,
                                DueDate = order.DueDate,
                                EntryDate = order.EntryDate,
                                InvoiceId = order.InvoiceId,
                                LastStatus = order.LastStatus,
                                LastStep = order.LastStep,
                                NetValue = order.NetValue,
                                Reference = order.Reference,
                                PaymentPeriodDays = order.PaymentPeriodDays,
                                RemarksArab = order.RemarksArab,
                                RemarksEng = order.RemarksEng,
                                RequestDefId = order.RequestDefId,
                                RequestId = order.RequestId,
                                Status = order.Status,
                                StatusId = order.StatusId,
                                Step = order.Step,
                                ClientId = order.ClientId,
                                ClientName = Client_d.NameArab,
                                TotalValue = order.TotalValue,
                                UserId = order.UserId,
                                VatPercent = order.VatPercent,
                                ShipmentTypeName = shipmentType_d.NameArab,
                                StepName = order.StepName,
                                StatusName = order.StatusName,
                                BranchId = order.BranchId,
                                BranchName = branch.Name_Arab,
                                UserDesc = order.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();

                return Json(new { data });
            }

            if (ApproveDefId == 7) // أمر توريد
            {
                var data = (from returnSo in dataTable.ToCollection<StockOutListIndex>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on returnSo.ClientId equals client.BaseId
                            join branch in _branchService.GetAll().AsQueryable() on returnSo.BranchId equals branch.BaseId
                            select new StockOutListIndex
                            {
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                ClientId = returnSo.ClientId,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                ClientName = client.NameArab,
                                BranchId = returnSo.BranchId,
                                BranchName = returnSo.BranchName,
                                TransactionTypeId = returnSo.TransactionTypeId,
                                TransactionTypeName = returnSo.TransactionTypeName,
                                BranchStockName = branch.Name_Arab,
                                SellOrderId = returnSo.SellOrderId
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 8) // مرتجع العميل
            {
                var data = (from returnSo in dataTable.ToCollection<StockOutReturnIndexList>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on returnSo.ClientId equals client.BaseId
                            select new StockOutReturnIndexList
                            {
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                ClientId = returnSo.ClientId,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                ClientName = client.NameArab,
                                Reference = returnSo.Reference,
                                TotalValue = returnSo.TotalValue,
                                BranchId = returnSo.BranchId,
                                BranchName = returnSo.BranchName,
                                OrderId = returnSo.OrderId,
                                TransactionTypeId = returnSo.TransactionTypeId,
                                TransactionTypeName = returnSo.TransactionTypeName
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 9) // فاتورة العملاء
            {
                var data = (from invoice in dataTable.ToCollection<ClientInvoiceListIndex>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on invoice.ClientId equals client.BaseId
                            select new ClientInvoiceListIndex
                            {
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                ClientId = invoice.ClientId,
                                ClientName = client.NameArab,
                                UserId = invoice.UserId,
                                SellOrderId = invoice.SellOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                IsDeleted = invoice.IsDeleted,
                                NetValue = invoice.NetValue,
                                VatValue = invoice.VatValue,
                                TotalValue = invoice.TotalValue,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 10) // مطالبة العملاء
            {
                var data = (from claim in dataTable.ToCollection<ClientClaimIndexList>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on claim.ClientId equals client.BaseId
                            select new ClientClaimIndexList
                            {
                                DocDate = claim.DocDate,
                                EntryDate = claim.EntryDate,
                                LastStatus = claim.LastStatus,
                                LastStep = claim.LastStep,
                                RequestDefId = claim.RequestDefId,
                                RequestId = claim.RequestId,
                                Status = claim.Status,
                                Step = claim.Step,
                                ClientId = claim.ClientId,
                                ClientName = client.NameArab,
                                UserId = claim.UserId,
                                Remarks = claim.Remarks,
                                DeductionTotal = claim.DeductionTotal,
                                ReturnTotal = claim.ReturnTotal,
                                TotalAfterDeduction = claim.TotalAfterDeduction,
                                InvoiceTotal = claim.InvoiceTotal,
                                IsClosed = claim.IsClosed,
                                UserDesc = claim.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                return Json(new { data });
            }

            if (ApproveDefId == 11) // مرتجع اذن استلام
            {
                var data = (from returnSo in dataTable.ToCollection<StockInReturnListType>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on returnSo.SupplierId equals supplier
                                .BaseId
                            select new StockInReturnListType
                            {
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                SupplierId = returnSo.SupplierId,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                SupplierName = supplier.Name_Arab,
                                Reference = returnSo.Reference,
                                TotalValue = returnSo.TotalValue,
                                BranchId = returnSo.BranchId,
                                BranchName = returnSo.BranchName,
                            }).ToList();
                return Json(new { data });
            }
            return Json(new { dataTable });
        }

        public IActionResult ReadFilterDx(DataSourceLoadOptions loadOptions, int Id, int ApproveDefId)
        {
            string UserId = HttpContext.Session.GetString("UserId");
            DataTable dataTable = new DataTable();
            dataTable = _requestService.Approve_GetStepData(Id);
            if (ApproveDefId == 1) // طلب شراء
            {
                var data = (from order in dataTable.ToCollection<RequestPurchaseOrderHeaderListResultVm>().ToList()
                                join supplier in _supplierService.GetAll().AsQueryable() on order.SupplierId equals supplier.BaseId
                            join branch in _branchService.GetAll().AsQueryable() on order.BranchId equals branch.BaseId
                            join shipmentType in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals
                                shipmentType.BaseId
                            select new RequestPurchaseOrderHeaderListResultVm
                            {
                                BranchId = order.BranchId,
                                BranchStockId = order.BranchStockId,
                                ShipmentTypeId = order.ShipmentTypeId,
                                Closed = order.Closed,
                                CreditPayment = order.CreditPayment,
                                CustomerId = order.CustomerId,
                                DeliveryDate = order.DeliveryDate,
                                DocDate = order.DocDate,
                                DueDate = order.DueDate,
                                EntryDate = order.EntryDate,
                                InvoiceId = order.InvoiceId,
                                LastStatus = order.LastStatus,
                                LastStep = order.LastStep,
                                NetAfterTax = order.NetAfterTax,
                                Reference = order.Reference,
                                PaymentPeriodDays = order.PaymentPeriodDays,
                                RemarksArab = order.RemarksArab,
                                RemarksEng = order.RemarksEng,
                                RequestDefId = order.RequestDefId,
                                RequestId = order.RequestId,
                                Status = order.Status,
                                StatusId = order.StatusId,
                                Step = order.Step,
                                SupplierId = order.SupplierId,
                                SupplierName = supplier.Name_Arab,
                                TotalValue = order.TotalValue,
                                UserId = order.UserId,
                                VatPercent = order.VatPercent,
                                BranchName = branch.Name_Arab,
                                ShipmentTypeName = shipmentType.NameArab,
                                UserDesc = order.UserDesc.Split(";")[0].Split("=")[1],
                                NetValue = order.NetValue,
                                VatValue = order.VatValue

                            }).AsQueryable();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(dataDx.data);
            }

            if (ApproveDefId == 2) // طلب استلام
            {
                var data = (from stockIn in dataTable.ToCollection<StockInResultListVm>().ToList()
                            from supplier in _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.SupplierId).DefaultIfEmpty()
                            from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.BranchId)
                            from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.PurchaseOrderId).DefaultIfEmpty()
                            from stockOut in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.StockOutHeaderId).DefaultIfEmpty()
                            //from globetransferHeader in _pharmacyGlobalTransferHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.TransferOrderId).DefaultIfEmpty()
                            //from fromBranch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId ==  (globetransferHeader == null ? 0 : globetransferHeader.FromBranchId)).DefaultIfEmpty()
                            select new StockInResultListVm
                            {
                                POReceiptId = po == null ? (int?)null : po.ReceiptId,
                                ReceiptId = stockIn.ReceiptId,
                                BranchId = stockIn.BranchId,
                                DocDate = stockIn.DocDate,
                                EntryDate = stockIn.EntryDate,
                                LastStatus = stockIn.LastStatus,
                                LastStep = stockIn.LastStep,
                                RequestDefId = stockIn.RequestDefId,
                                RequestId = stockIn.RequestId,
                                Status = stockIn.Status,
                                Step = stockIn.Step,
                                SupplierId = stockIn.SupplierId,
                                UserId = stockIn.UserId,
                                BranchName = branch.Name_Arab,
                                SupplierName = supplier != null ? supplier.Name_Arab : "غير متوفر",
                                IsDeleted = stockIn.IsDeleted,
                                Notes = stockIn.Notes,
                                PurchaseOrderId = stockIn.PurchaseOrderId,
                                BranchStockId = stockIn.BranchStockId,
                                DocHeaderId = stockIn.DocHeaderId,
                                ActionType = stockIn.ActionType,
                                UserDesc = stockIn.UserDesc.Split(";")[0].Split("=")[1],
                                ActionDate = stockIn.ActionDate,
                                StockOutHeaderId = stockIn.StockOutHeaderId,
                                Hide = stockIn.Hide,
                                InvoiceIssued = stockIn.InvoiceIssued,
                                BranchStockName = stockIn.BranchStockName,
                                TransferOrderId = stockIn.TransferOrderId,
                                TransactionTypeName = stockIn.TransactionTypeId == 1 ? "من امر شراء" : "من طلب شراء",
                                IsPoOrder = stockIn.PurchaseOrderId > 0 ? true : false,
                                StockOutReceiptId = stockOut == null ? (int?)null : stockOut.ReceiptId,
                                //TransferReceiptId = globetransferHeader == null ? (int?)null : globetransferHeader.BaseId,
                                //FromBranchId = fromBranch == null ? (int?)null : fromBranch.BaseId,
                                //FromBranchName =fromBranch == null ? "غير متوفر" :  fromBranch.Name_Arab
                            }).AsQueryable();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(dataDx.data);
            }

            if (ApproveDefId == 13) // طلب استلام مباشر
            {
                var data = (from stockIn in dataTable.ToCollection<StockInResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on stockIn.SupplierId equals supplier
                                .BaseId
                            join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                            select new StockInResultListVm
                            {
                                BranchId = stockIn.BranchId,
                                DocDate = stockIn.DocDate,
                                EntryDate = stockIn.EntryDate,
                                LastStatus = stockIn.LastStatus,
                                LastStep = stockIn.LastStep,
                                RequestDefId = stockIn.RequestDefId,
                                RequestId = stockIn.RequestId,
                                Status = stockIn.Status,
                                Step = stockIn.Step,
                                SupplierId = stockIn.SupplierId,
                                UserId = stockIn.UserId,
                                BranchName = branch.Name_Arab,
                                SupplierName = supplier.Name_Arab,
                                IsDeleted = stockIn.IsDeleted,
                                Notes = stockIn.Notes,
                                PurchaseOrderId = stockIn.PurchaseOrderId,
                                BranchStockId = stockIn.BranchStockId,
                                DocHeaderId = stockIn.DocHeaderId,
                                ActionType = stockIn.ActionType,
                                UserDesc = stockIn.UserDesc?.Split(";")[0].Split("=")[1],
                                ActionDate = stockIn.ActionDate,
                                Hide = stockIn.Hide,
                                InvoiceIssued = stockIn.InvoiceIssued,
                                BranchStockName = stockIn.BranchStockName
                            }).AsQueryable();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(dataDx.data);
            }

            if (ApproveDefId == 3) // فاتورة الموردين
            {
                var data = (from invoice in dataTable.ToCollection<InvoiceResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier
                                .BaseId
                            join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on invoice.PurchaseOrderId equals po
                                .BaseId
                            select new InvoiceResultListVm
                            {
                                PoReceiptId = po.ReceiptId,
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                SupplierId = invoice.SupplierId,
                                SupplierName = supplier.Name_Arab,
                                UserId = invoice.UserId,
                                PurchaseOrderId = invoice.PurchaseOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                Notes = invoice.Notes,
                                ActionType = invoice.ActionType,
                                ActionDate = invoice.ActionDate,
                                DocHeaderId = invoice.DocHeaderId,
                                Hide = invoice.Hide,
                                IsDeleted = invoice.IsDeleted,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 4) // مرتجعات
            {
                var data = (from invoice in dataTable.ToCollection<InvoiceResultListVm>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier
                                .BaseId
                            select new InvoiceResultListVm
                            {
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                SupplierId = invoice.SupplierId,
                                SupplierName = supplier.Name_Arab,
                                UserId = invoice.UserId,
                                PurchaseOrderId = invoice.PurchaseOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                Notes = invoice.Notes,
                                ActionType = invoice.ActionType,
                                ActionDate = invoice.ActionDate,
                                DocHeaderId = invoice.DocHeaderId,
                                Hide = invoice.Hide,
                                IsDeleted = invoice.IsDeleted,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1]
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 5) // مطالبة مورد
            {
                var data = (from claim in dataTable.ToCollection<SupplierClaimResultList>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on claim.SupplierId equals supplier.BaseId
                            select new SupplierClaimResultList
                            {
                                DocDate = claim.DocDate,
                                EntryDate = claim.EntryDate,
                                LastStatus = claim.LastStatus,
                                LastStep = claim.LastStep,
                                RequestDefId = claim.RequestDefId,
                                RequestId = claim.RequestId,
                                Status = claim.Status,
                                Step = claim.Step,
                                SupplierId = claim.SupplierId,
                                UserId = claim.UserId,
                                Remarks = claim.Remarks,
                                Notes = claim.Notes,
                                ActionType = claim.ActionType,
                                ActionDate = claim.ActionDate,
                                DocHeaderId = claim.DocHeaderId,
                                Hide = claim.Hide,
                                UserDesc = claim.UserDesc.Split(";")[0].Split("=")[1],
                                ReturnTotal = claim.ReturnTotal,
                                InvoiceTotal = claim.InvoiceTotal,
                                TotalAfterDeduction = claim.TotalAfterDeduction,
                                DeductionTotal = claim.DeductionTotal,
                                IsClosed = claim.IsClosed,
                                SupplierName = supplier.Name_Arab
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 7) // أمر صرف
            {
                var data = (from returnSo in dataTable.ToCollection<StockOutListIndex>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on returnSo.ClientId equals client.BaseId into
                                result
                            from res in result.DefaultIfEmpty()
                            join branch in _branchService.GetAll().AsQueryable() on returnSo.BranchId equals branch.BaseId
                            join sellOrder in _sellOrderHeaderService.GetAll().AsQueryable() on returnSo.SellOrderId equals
                                sellOrder.BaseId into res2
                            from result2 in res2.DefaultIfEmpty()
                            select new StockOutListIndex
                            {
                                SellOrderReceiptId = result2 == null ? (int?)null : result2.ReceiptId,
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                ClientId = res != null ? returnSo.ClientId : 0,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                ClientName = res != null ? res.NameArab : "غير متوفر",
                                BranchId = returnSo.BranchId,
                                BranchName = branch.Name_Arab,
                                TransactionTypeId = returnSo.TransactionTypeId,
                                TransactionTypeName = returnSo.TransactionTypeId == 6 ? "من امر بيع" : "من طلب شراء",
                                BranchStockName = branch.Name_Arab,
                                SellOrderId = returnSo.SellOrderId,
                                StatusName = returnSo.StatusName,
                                StepName = returnSo.StepName,
                                TransferOrderId = returnSo.TransferOrderId,
                                IsSellOrder = returnSo.SellOrderId > 0 ? true : false
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 8) // مرتجع العميل
            {
                var data = (from returnSo in dataTable.ToCollection<StockOutReturnIndexList>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on returnSo.ClientId equals client.BaseId
                            join sellOrder in _sellOrderHeaderService.GetAll().AsQueryable() on returnSo.OrderId equals
                                sellOrder.BaseId
                            select new StockOutReturnIndexList
                            {
                                SellOrderReceiptId = sellOrder.ReceiptId,
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                ClientId = returnSo.ClientId,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                ClientName = client.NameArab,
                                Reference = returnSo.Reference,
                                TotalValue = returnSo.TotalValue,
                                BranchId = returnSo.BranchId,
                                BranchName = returnSo.BranchName,
                                OrderId = returnSo.OrderId,
                                TransactionTypeId = returnSo.TransactionTypeId,
                                TransactionTypeName = returnSo.TransactionTypeName,
                                StatusName = returnSo.StatusName,
                                StepName = returnSo.StepName
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 6) // طلب امر توريد
            {
                var data = (from order in dataTable.ToCollection<SellOrderHeaderRequestReault>().ToList()
                            join Client_d in _clientService.GetAll().AsQueryable() on order.ClientId equals Client_d.BaseId
                            join branch in _branchService.GetAll().AsQueryable() on order.BranchId equals branch.BaseId
                            //join shipmentType_d in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals shipmentType_d.BaseId
                            select new SellOrderHeaderRequestReault
                            {
                                ShipmentTypeId = order.ShipmentTypeId,
                                Closed = order.Closed,
                                CreditPayment = order.CreditPayment,
                                DeliveryDate = order.DeliveryDate,
                                DocDate = order.DocDate,
                                DueDate = order.DueDate,
                                EntryDate = order.EntryDate,
                                InvoiceId = order.InvoiceId,
                                LastStatus = order.LastStatus,
                                LastStep = order.LastStep,
                                NetValue = order.NetValue,
                                Reference = order.Reference,
                                PaymentPeriodDays = order.PaymentPeriodDays,
                                RemarksArab = order.RemarksArab,
                                RemarksEng = order.RemarksEng,
                                RequestDefId = order.RequestDefId,
                                RequestId = order.RequestId,
                                Status = order.Status,
                                StatusId = order.StatusId,
                                Step = order.Step,
                                ClientId = order.ClientId,
                                ClientName = Client_d.NameArab,
                                TotalValue = order.TotalValue,
                                UserId = order.UserId,
                                VatPercent = order.VatPercent,
                                //ShipmentTypeName = shipmentType_d.NameArab,
                                StepName = order.StepName,
                                StatusName = order.StatusName,
                                BranchId = order.BranchId,
                                BranchName = branch.Name_Arab,
                                IsRevised = order.IsRevised,
                                UserDesc = order.UserDesc.Split(";")[0].Split("=")[1],
                            }).OrderByDescending(x => x.RequestId).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 9) // فاتورة العملاء
            {
                var data = (from invoice in dataTable.ToCollection<ClientInvoiceListIndex>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on invoice.ClientId equals client.BaseId
                            join sellOrder in _sellOrderHeaderService.GetAll().AsQueryable() on invoice.SellOrderId equals
                                sellOrder.BaseId
                            select new ClientInvoiceListIndex
                            {
                                SellOrderReceiptId = sellOrder.ReceiptId,
                                DocDate = invoice.DocDate,
                                EntryDate = invoice.EntryDate,
                                LastStatus = invoice.LastStatus,
                                LastStep = invoice.LastStep,
                                RequestDefId = invoice.RequestDefId,
                                RequestId = invoice.RequestId,
                                Status = invoice.Status,
                                Step = invoice.Step,
                                ClientId = invoice.ClientId,
                                UserId = invoice.UserId,
                                ClientName = client.NameArab,
                                SellOrderId = invoice.SellOrderId,
                                Remarks = invoice.Remarks,
                                Reference = invoice.Reference,
                                IsDeleted = invoice.IsDeleted,
                                NetValue = invoice.NetValue,
                                VatValue = invoice.VatValue,
                                TotalValue = invoice.TotalValue,
                                StatusName = invoice.StatusName,
                                StepName = invoice.StepName,
                                UserDesc = invoice.UserDesc.Split(";")[0].Split("=")[1],
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 10) // مطالبة العملاء
            {
                var data = (from claim in dataTable.ToCollection<ClientClaimIndexList>().ToList()
                            join client in _clientService.GetAll().AsQueryable() on claim.ClientId equals client.BaseId
                            select new ClientClaimIndexList
                            {
                                DocDate = claim.DocDate,
                                EntryDate = claim.EntryDate,
                                LastStatus = claim.LastStatus,
                                LastStep = claim.LastStep,
                                RequestDefId = claim.RequestDefId,
                                RequestId = claim.RequestId,
                                Status = claim.Status,
                                Step = claim.Step,
                                ClientId = claim.ClientId,
                                ClientName = client.NameArab,
                                UserId = claim.UserId,
                                Remarks = claim.Remarks,
                                DeductionTotal = claim.DeductionTotal,
                                ReturnTotal = claim.ReturnTotal,
                                TotalAfterDeduction = claim.TotalAfterDeduction,
                                InvoiceTotal = claim.InvoiceTotal,
                                IsClosed = claim.IsClosed,
                                StepName = claim.StepName,
                                StatusName = claim.StatusName,
                                UserDesc = claim.UserDesc.Split(";")[0].Split("=")[1],
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 11) // مرتجع اذن استلام
            {
                var data = (from returnSo in dataTable.ToCollection<StockInReturnListType>().ToList()
                            join supplier in _supplierService.GetAll().AsQueryable() on returnSo.SupplierId equals supplier
                                .BaseId
                            select new StockInReturnListType
                            {
                                DocDate = returnSo.DocDate,
                                EntryDate = returnSo.EntryDate,
                                LastStatus = returnSo.LastStatus,
                                LastStep = returnSo.LastStep,
                                RequestDefId = returnSo.RequestDefId,
                                RequestId = returnSo.RequestId,
                                Status = returnSo.Status,
                                Step = returnSo.Step,
                                SupplierId = returnSo.SupplierId,
                                UserId = returnSo.UserId,
                                Remarks = returnSo.Remarks,
                                Notes = returnSo.Notes,
                                ActionType = returnSo.ActionType,
                                ActionDate = returnSo.ActionDate,
                                DocHeaderId = returnSo.DocHeaderId,
                                Hide = returnSo.Hide,
                                UserDesc = returnSo.UserDesc.Split(";")[0].Split("=")[1],
                                SupplierName = supplier.Name_Arab,
                                Reference = returnSo.Reference,
                                TotalValue = returnSo.TotalValue,
                                BranchId = returnSo.BranchId,
                                BranchName = returnSo.BranchName,
                                StatusName = returnSo.StatusName,
                                StepName = returnSo.StepName,
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            if (ApproveDefId == 12) // امر التحويل
            {
                var data = (from transferOrder in dataTable.ToCollection<TransferOrderListTypeVm>().ToList()
                            from ToBranch in _branchService.GetAll().AsQueryable()
                                .Where(x => x.BaseId == transferOrder.ToBranchId)
                            from FromBranch in _branchService.GetAll().AsQueryable()
                                .Where(x => x.BaseId == transferOrder.FromBranchId)
                            select new TransferOrderListTypeVm
                            {
                                RequestId = transferOrder.RequestId,
                                RequestDefId = transferOrder.RequestDefId,
                                Step = transferOrder.Step,
                                Status = transferOrder.Status,
                                LastStep = transferOrder.LastStep,
                                LastStatus = transferOrder.LastStatus,
                                UserId = transferOrder.UserId,
                                DocDate = transferOrder.DocDate,
                                EntryDate = transferOrder.EntryDate,
                                StockInHeaderId = transferOrder.StockInHeaderId,
                                StockOutHeaderId = transferOrder.StockOutHeaderId,
                                FromBranchId = transferOrder.FromBranchId,
                                ToBranchId = transferOrder.ToBranchId,
                                Reference = transferOrder.Reference,
                                Closed = transferOrder.Closed,
                                Remarks = transferOrder.Remarks,
                                IsDeleted = transferOrder.IsDeleted,
                                Notes = transferOrder.Notes,
                                ActionType = transferOrder.ActionType,
                                ActionDate = transferOrder.ActionDate,
                                DocHeaderId = transferOrder.DocHeaderId,
                                Hide = transferOrder.Hide,
                                UserDesc = transferOrder.UserDesc.Split(";")[0].Split("=")[1],
                                ShipmentTypeId = transferOrder.ShipmentTypeId,
                                FromBranchName = FromBranch.Name_Arab,
                                ToBranchName = ToBranch.Name_Arab,
                                StatusName = transferOrder.StatusName,
                                StepName = transferOrder.StepName
                            }).ToList();
                var dataDx = DataSourceLoader.Load(data, loadOptions);
                return Json(new { dataDx.data });
            }

            return Json(new { dataTable });
        }

        [HttpGet]
        public IActionResult GetStatuses(int Id, DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_requestService.Approve_GetUserStepStatuses(Id), loadOptions);
            return Json(new { data });
        }

        [HttpPost]
        public IActionResult postData(int id, List<RequestListType> model, List<int> poIds, List<int> soIds)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            var EmpRequestType = model.ToList();
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var returnModel = new List<RequestResultVm>();
            var errorModel = new RequestResultVm();
            try
            {
                var RequestDefId = model.Select(x => x.RequestDefId).FirstOrDefault();

                #region التحقق من وجود أمر التحويل لأوامر الصرف
                if (RequestDefId == 15) // أمر صرف
                {
                    foreach (var item in model)
                    {
                        // الحصول على StockOutHeader المرتبط بالطلب
                        var request = _requestService.GetAll().AsQueryable()
                            .FirstOrDefault(x => x.RequestId == item.RequestId && x.RequestDefId == item.RequestDefId);

                        if (request != null)
                        {
                            // تحويل RequestContent إلى كائن StockOutHeaderRequest
                            var stockOutHeaderRequest = DeserializeObject<StockOutHeader>(request.RequestContent);

                            // التحقق من وجود TransferOrderId
                            if (stockOutHeaderRequest.TransferOrderId.HasValue && stockOutHeaderRequest.TransferOrderId > 0)
                            {
                                // التحقق من وجود أمر التحويل في قاعدة البيانات
                                var transferOrderExists = _transferOrderHeaderService.GetAll().AsQueryable()
                                    .Any(x => x.BaseId == stockOutHeaderRequest.TransferOrderId.Value);

                                if (!transferOrderExists)
                                {
                                    // إذا لم يوجد أمر التحويل، قم بتعيينه إلى null
                                    stockOutHeaderRequest.TransferOrderId = null;

                                    // تحديث محتوى الطلب
                                    request.RequestContent = SerializeObject(stockOutHeaderRequest);
                                    _requestService.Update(request);

                                    // تحديث StockOutHeader نفسه إذا كان موجودًا بالفعل
                                    var stockOutHeader = _stockOutHeaderService.GetAll().AsQueryable()
                                        .FirstOrDefault(x => x.BaseId == item.RequestId);

                                    if (stockOutHeader != null)
                                    {
                                        stockOutHeader.TransferOrderId = null;
                                        _stockOutHeaderService.Update(stockOutHeader);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region الامتناع عن الموافقة لامر الشراء اذا كانت القيم بصفر و يوجد
                var headerRequestDef = model.Select(x => x.RequestDefId).FirstOrDefault();
                var detailRequestDef = headerRequestDef + 1;

                if (headerRequestDef == 1 && detailRequestDef == 2)
                {
                    foreach (var item in model)
                    {
                        var poHeader = DeserializeObject<PurchaseOrderHeaderRequest>(_requestService.GetAll().AsQueryable().Where(x => x.RequestId == item.RequestId && x.RequestDefId == headerRequestDef).Select(x => x.RequestContent).FirstOrDefault());

                        var poDetails = _requestService.GetAll().AsQueryable().Where(x => x.RequestId == item.RequestId && x.RequestDefId == detailRequestDef).Select(x => x.RequestContent).ToList();
                        foreach (var detail in poDetails)
                        {
                            var detailInReq = DeserializeObject<PurchaseOrderDetailRequest>(detail);
                            if ((detailInReq.NetValue == null || detailInReq.NetValue <= 0 || detailInReq.TotalPrice <= 0 || detailInReq.TotalValue <= 0) && detailInReq.Quantity > 0)
                            {
                                ViewBag.id = id;
                                errorModel.STATUS = false;
                                errorModel.MESSAGE = "عفواً يوجد أصناف بقيم صفر برجاء المراجعة";
                                returnModel.Add(errorModel);
                                return View(returnModel);
                            }
                        }
                    }
                }
                #endregion

                returnModel = _requestService.Approve_RequestApprove(model.ListToDataTable(), UserName, UserId, IPAddress);
                ViewBag.id = id;

                foreach (var item in returnModel.Where(x => x.ApproveId > 0).Distinct(x => x.RequestId))
                {
                    var state = false;
                    var tableName = ""; var myApproveId = 0; var myRequestDefId = 0;
                    while (state == false)
                    {
                        try
                        {
                            var approveId = item.ApproveId;

                            if (RequestDefId == 3) // StockIn
                            {
                                tableName = "StockIn"; myApproveId = approveId; myRequestDefId = RequestDefId;

                                var bal = GetStockInForCurrentBalance(approveId);
                                _itemCostService.UpdateCost(bal, RequestDefId);

                                //foreach (var b in bal)  //-------------->> cost area
                                //{
                                // _itemCostService.UpdateCost2(b);
                                //}

                                _itemCurrentBalanceService.UpdateItemBalance(bal, RequestDefId);
                            }
                            if (RequestDefId == 25) // StockIn
                            {
                                tableName = "StockIn"; myApproveId = approveId; myRequestDefId = RequestDefId;

                                var bal = GetStockInForCurrentBalance(approveId);
                                _itemCostService.UpdateCostOneLevel(bal, RequestDefId);

                                _itemCurrentBalanceService.UpdateItemBalance(bal, RequestDefId);
                            }

                            if (RequestDefId == 21) // StockInReturn
                            {
                                tableName = "StockInReturn"; myApproveId = approveId; myRequestDefId = RequestDefId;

                                var bal = GetStockInRetForCurrentBalance(approveId);
                                _itemCostService.UpdateCost(bal, RequestDefId);
                                //_itemCurrentBalanceService.UpdateItemBalance(bal, RequestDefId);
                                foreach (var b in bal)
                                {
                                    _itemCurrentBalanceService.DeductFromBalance(b);
                                }
                                _itemCurrentBalanceService.UpdateItemCostIfZeroBalance();
                            }

                            if (RequestDefId == 15) // StockOut
                            {
                                tableName = "StockOut"; myApproveId = approveId; myRequestDefId = RequestDefId;

                                var bal = GetStockOutForCurrentBalance(approveId);
                                //_itemCurrentBalanceService.UpdateItemBalance(bal, RequestDefId);
                                foreach (var b in bal)
                                {
                                    _itemCurrentBalanceService.TransferItemBalance(b);
                                    _itemCurrentBalanceService.HandleItemCost(b);
                                }
                            }

                            if (RequestDefId == 13) // StockOutReturn
                            {
                                tableName = "StockOutReturn";
                                myApproveId = approveId; myRequestDefId = RequestDefId;

                                var bal = GetStockOutRetForCurrentBalance(approveId);
                                _itemCostService.UpdateCost(bal, RequestDefId); //-------------->> cost area
                                                                                //foreach (var b in bal)
                                                                                //{
                                                                                //    _itemCostService.UpdateCost2(b);
                                                                                //}
                                _itemCurrentBalanceService.UpdateItemBalance(bal, RequestDefId);
                            }
                            state = true;
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            var log = new CriticalLog()
                            {
                                BaseId = _criticalLogService.GetMaxId(),
                                ActionDate = DateTime.Now,
                                ExceptionMessage = e?.Message,
                                InnerExceptionMessage = e.InnerException?.Message,
                                LogType = "Error",
                                OperationName = "Tarseed",
                                TableName = tableName,
                                Notes = $"ApproveId={myApproveId}/RequestDefId={myRequestDefId}",
                                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";"),
                                Hide = false,
                                ActionType = "I"
                            };
                            _criticalLogService.Insert(log);
                        }
                    }
                }

                if (poIds != null)
                {
                    foreach (var po in poIds.Distinct())
                    {
                        CheckPoReceive(po);
                        CheckSupplierInvoice(po);
                    }
                }

                if (soIds != null)
                {
                    foreach (var so in soIds.Distinct())
                    {
                        CheckSoReceive(so);
                        CheckClientInvoice(so);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                ViewBag.id = id;

                if (poIds != null)
                {
                    foreach (var po in poIds.Distinct())
                    {
                        CheckPoReceive(po);
                        CheckSupplierInvoice(po);
                    }
                }

                if (soIds != null)
                {
                    foreach (var so in soIds.Distinct())
                    {
                        CheckSoReceive(so);
                        CheckClientInvoice(so);
                    }
                }
            }

            returnModel = returnModel.ToList();
            return View(returnModel);
        }


        //Supplier
        private void CheckPoReceive(int id)
        {
            bool stockInCompleted = _stockInDetailService.IsPoReceivedCompleted(id);
            if (stockInCompleted)
            {
                var poModel = _purchaseOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (poModel != null)
                {
                    poModel.StatusId = 2; // تم استلام الكمية كاملة
                    _purchaseOrderHeaderService.Update(poModel);
                }
            }
        }

        private void CheckSupplierInvoice(int id)
        {
            bool invoiceCompleted = _supplierInvoiceDetailService.IsSupplierInvoiceCompleted(id);
            if (invoiceCompleted)
            {
                var poModel = _purchaseOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (poModel != null)
                {
                    poModel.StatusId = 3; // تم اصدار الفاتورة
                    _purchaseOrderHeaderService.Update(poModel);
                }
            }
        }


        //Client


        private void CheckSoReceive(int id)
        {
            bool stockOutCompleted = _stockOutReturnDetailService.IsSoReceivedCompleted(id);
            if (stockOutCompleted)
            {
                var poModel = _sellOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (poModel != null)
                {
                    poModel.StatusId = 2; // تم توريد الكمية كاملة
                    _sellOrderHeaderService.Update(poModel);
                }
            }
        }

        private void CheckClientInvoice(int id)
        {
            bool invoiceCompleted = _clientInvoiceDetailService.IsClientInvoiceCompleted(id);
            if (invoiceCompleted)
            {
                var poModel = _sellOrderHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (poModel != null)
                {
                    poModel.StatusId = 3; // تم اصدار الفاتورة
                    _sellOrderHeaderService.Update(poModel);
                }
            }
        }

        public List<NewItemBalanceVM> GetStockInForCurrentBalance(int id)
        {



            //---------------------------------------------------------------------------------------------------------
            var totalBalance = from stkIn in _stockInDetailService.GetAll().AsQueryable().Where(x => x.StockInId == id)
                    .Select(x => new { x.ItemId, x.StockInHeader.BranchId, x.ItemPackageId }).Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkIn.ItemId && x.BranchId == stkIn.BranchId && x.ItemPackageId == stkIn.ItemPackageId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId, currBalance.ItemPackageId }
                into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity),
                                   ItemPackageId = g.Key.ItemPackageId
                               };


            var item = from stockIn in _stockInDetailService.GetAll().Where(x => x.StockInId == id)
                       from stockInHeader in _stockInHeaderService.GetAll().Where(n => n.BaseId == stockIn.StockInId)
                       from itemCost in _itemCostService.GetAll().Where(x =>
                           x.ItemId == stockIn.ItemId && x.BranchId == stockInHeader.BranchId/* && x.ItemPackageId == stockIn.ItemPackageId*/).DefaultIfEmpty() //----> costarea
                       from itemCurrent in _itemCurrentBalanceService.GetAll().Where(x =>
                               x.ItemId == stockIn.ItemId
                               && x.ExpireDate ==
                               stockIn.ExpireDate &&
                               x.BatchNumber ==
                               stockIn.BatchNumber &&
                               x.ConsumerPrice ==
                               stockIn.ConsumerPrice
                               && x.BranchId ==
                               stockInHeader.BranchId
                               && x.ItemPackageId == stockIn.ItemPackageId)
                           .DefaultIfEmpty()
                           //from itemTotalBalance in totalBalance.Where(x =>
                           //        x.ItemId == stockIn.ItemId && x.BranchId == stockIn.StockInHeader.BranchId && x.ItemPackageId == stockIn.ItemPackageId)
                           //    .DefaultIfEmpty()
                       select new NewItemBalanceVM()
                       {
                           ItemId = stockIn.ItemId,
                           BranchId = stockInHeader.BranchId,
                           ConsumerPrice = stockIn.ConsumerPrice,
                           ExpireDate = stockIn.ExpireDate,
                           BatchNumber = stockIn.BatchNumber,
                           Quantity = stockIn.QuantityReceived.GetValueOrDefault() +
               stockIn.BonusReceived.GetValueOrDefault(),
                           Price = (stockIn.QuantityReceived.GetValueOrDefault() + stockIn.BonusReceived.GetValueOrDefault()) != 0
        ? stockIn.TotalPrice / (stockIn.QuantityReceived.GetValueOrDefault() + stockIn.BonusReceived.GetValueOrDefault())
        : 0, // Handle zero denominator appropriately
                           CostPrice = itemCost != null ? itemCost.CostValue : 0,
                           CurrentBalance = itemCurrent != null ? itemCurrent.BalanceQuantity : 0,
                           TotalCurrentBalance = GetTotalCurrentBalance(stockIn.ItemId),
                           CostBaseId = itemCost != null ? itemCost.BaseId : 0,
                           BalanceBaseId = itemCurrent != null ? itemCurrent.BaseId : 0,
                           ItemPackageId = stockIn.ItemPackageId
                       };


            return item.ToList();
        }
        public List<NewItemBalanceVM> GetStockInForDirctCurrentBalance(int id)
        {
            var totalBalance = from stkIn in _stockInDetailService.GetAll()
                       .AsQueryable()
                       .Where(x => x.StockInId == id)
                       .Select(x => new { x.ItemId, x.StockInHeader.BranchId })
                       .Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkIn.ItemId && x.BranchId == stkIn.BranchId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId }
                       into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity)
                               };

            var item = from stockIn in _stockInDetailService.GetAll().Where(x => x.StockInId == id)
                       from stockInHeader in _stockInHeaderService.GetAll().Where(n => n.BaseId == stockIn.StockInId)
                       from itemCost in _itemCostService.GetAll().Where(x =>
                           x.ItemId == stockIn.ItemId && x.BranchId == stockInHeader.BranchId).DefaultIfEmpty()
                       from itemCurrent in _itemCurrentBalanceService.GetAll().Where(x =>
                               x.ItemId == stockIn.ItemId
                               && x.ExpireDate == stockIn.ExpireDate
                               && x.BatchNumber == stockIn.BatchNumber
                               && x.ConsumerPrice == stockIn.ConsumerPrice
                               && x.BranchId == stockInHeader.BranchId)
                           .DefaultIfEmpty()
                       select new NewItemBalanceVM()
                       {
                           ItemId = stockIn.ItemId,
                           BranchId = stockInHeader.BranchId,
                           ConsumerPrice = stockIn.ConsumerPrice,
                           ExpireDate = stockIn.ExpireDate,
                           BatchNumber = stockIn.BatchNumber,
                           Quantity = stockIn.QuantityReceived.GetValueOrDefault() +
                                      stockIn.BonusReceived.GetValueOrDefault(),
                           Price = stockIn.TotalPrice /
                                   (stockIn.QuantityReceived.GetValueOrDefault() +
                                    stockIn.BonusReceived.GetValueOrDefault()),
                           CostPrice = itemCost?.CostValue ?? 0,
                           CurrentBalance = itemCurrent?.BalanceQuantity ?? 0,
                           TotalCurrentBalance = GetTotalCurrentBalance(stockIn.ItemId),
                           CostBaseId = itemCost?.BaseId ?? 0,
                           BalanceBaseId = itemCurrent?.BaseId ?? 0
                       };

            return item.ToList();
        }


        public decimal GetTotalCurrentBalance(int itemId)
        {
            var list = (
                            from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == itemId)
                            from balance in _itemCurrentBalanceService.GetAll().AsQueryable().Where(n => n.ItemPackageId == itemPackage.BaseId).DefaultIfEmpty()
                            select new
                            {
                                LevelId = itemPackage.LevelId,
                                PackageCount = itemPackage.PackageCount,
                                Balance = balance.BalanceQuantity
                            }).ToList();

            var t = list.ToList().OrderByDescending(n => n.LevelId).Aggregate(0, (x, y) => (x / y.PackageCount) + y.Balance);
            return t;
        }
        //need modifications
        public List<NewItemBalanceVM2> GetStockOutForCurrentBalance(int id)
        {
            var totalBalance = from stkOut in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == id)
                    .Select(x => new { x.ItemId, x.StockOutHeader.BranchId, x.ItemPackageId }).Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkOut.ItemId && x.BranchId == stkOut.BranchId && x.ItemPackageId == stkOut.ItemPackageId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId, currBalance.ItemPackageId }
                into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity),
                                   ItemPackageId = g.Key.ItemPackageId
                               };


            var item = from stockOut in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == id)
                       from itemCost in _itemCostService.GetAll().AsQueryable().Where(x =>
                           x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId /*&& x.ItemPackageId == stockOut.ItemPackageId*/).DefaultIfEmpty() //-------------->> cost area
                       from itemCurrent in _itemCurrentBalanceService.GetAll().AsQueryable().Where(x =>
                               x.ItemId == stockOut.ItemId
                               && x.ExpireDate ==
                               stockOut.ExpireDate &&
                               x.BatchNumber ==
                               stockOut.BatchNumber &&
                               x.ConsumerPrice ==
                               stockOut.ConsumerPrice
                               && x.BranchId ==
                               stockOut.StockOutHeader.BranchId
                               && x.ItemPackageId == stockOut.ItemPackageId)
                           .DefaultIfEmpty()
                       from itemTotalBalance in totalBalance.Where(x =>
                               x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId && x.ItemPackageId == stockOut.ItemPackageId)
                           .DefaultIfEmpty()
                       select new NewItemBalanceVM2()
                       {
                           ItemId = stockOut.ItemId,
                           BranchId = stockOut.StockOutHeader.BranchId,
                           ToBranchId = stockOut.StockOutHeader.ToBranch??0,
                           ConsumerPrice = stockOut.ConsumerPrice,
                           ExpireDate = stockOut.ExpireDate,
                           BatchNumber = stockOut.BatchNumber,
                           Quantity = stockOut.Quantity +
                                      stockOut.BonusQuantity.GetValueOrDefault(),
                           Price = stockOut.TotalPrice /
                                   (stockOut.Quantity +
                                    stockOut.BonusQuantity.GetValueOrDefault()),
                           CostPrice = 0,
                           CurrentBalance = itemCurrent.BalanceQuantity,
                           TotalCurrentBalance = itemTotalBalance.TotQuantity,
                           CostBaseId = 0,
                           BalanceBaseId = itemCurrent.BaseId,
                           ItemPackageId = stockOut.ItemPackageId //---------->> fuck area
                       };


            return item.ToList();
        }
        public List<NewTranferedItemBalanceVM> GetStockOutTransderedForCurrentBalance(int id)
        {
            var totalBalance = from stkOut in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == id)
                    .Select(x => new { x.ItemId, x.StockOutHeader.BranchId, x.ItemPackageId }).Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkOut.ItemId && x.BranchId == stkOut.BranchId && x.ItemPackageId == stkOut.ItemPackageId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId, currBalance.ItemPackageId }
                into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity),
                                   ItemPackageId = g.Key.ItemPackageId
                               };


            var item = from stockOut in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == id)
                       from itemCost in _itemCostService.GetAll().AsQueryable().Where(x =>
                           x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId /*&& x.ItemPackageId == stockOut.ItemPackageId*/).DefaultIfEmpty() //-------------->> cost area
                       from itemCurrent in _itemCurrentBalanceService.GetAll().AsQueryable().Where(x =>
                               x.ItemId == stockOut.ItemId
                               && x.ExpireDate ==
                               stockOut.ExpireDate &&
                               x.BatchNumber ==
                               stockOut.BatchNumber &&
                               x.ConsumerPrice ==
                               stockOut.ConsumerPrice
                               && x.BranchId ==
                               stockOut.StockOutHeader.BranchId
                               && x.ItemPackageId == stockOut.ItemPackageId)
                           .DefaultIfEmpty()
                       from itemTotalBalance in totalBalance.Where(x =>
                               x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId && x.ItemPackageId == stockOut.ItemPackageId)
                           .DefaultIfEmpty()
                       select new NewTranferedItemBalanceVM()
                       {
                           ItemId = stockOut.ItemId,
                           BranchId = stockOut.StockOutHeader.BranchId,
                           ToBranchId = stockOut.StockOutHeader.ToBranch??0,
                           ConsumerPrice = stockOut.ConsumerPrice,
                           ExpireDate = stockOut.ExpireDate,
                           BatchNumber = stockOut.BatchNumber,
                           Quantity = stockOut.Quantity +
                                      stockOut.BonusQuantity.GetValueOrDefault(),
                           Price = stockOut.TotalPrice /
                                   (stockOut.Quantity +
                                    stockOut.BonusQuantity.GetValueOrDefault()),
                           CostPrice = 0,
                           CurrentBalance = itemCurrent.BalanceQuantity,
                           TotalCurrentBalance = itemTotalBalance.TotQuantity,
                           CostBaseId = 0,
                           BalanceBaseId = itemCurrent.BaseId,
                           ItemPackageId = stockOut.ItemPackageId //---------->> fuck area
                       };


            return item.ToList();
        }

        public List<NewItemBalanceVM> GetStockInRetForCurrentBalance(int id)
        {
            
            var totalBalance = from stkIn in _stockInReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockInReturnHeaderId == id)
                    .Select(x => new { x.ItemId, x.StockInReturnHeader.BranchId , x.ItemPackageId }).Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkIn.ItemId && x.BranchId == stkIn.BranchId && x.ItemPackageId == stkIn.ItemPackageId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId , currBalance.ItemPackageId }
                into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity),
                                   ItemPackageId = g.Key.ItemPackageId

                               };


            var item = from stockIn in _stockInReturnDetailService.GetAll()
                    .Where(x => x.StockInReturnHeaderId == id)
                       from itemCost in _itemCostService.GetAll().Where(x =>
                           x.ItemId == stockIn.ItemId && x.BranchId == stockIn.StockInReturnHeader.BranchId).DefaultIfEmpty()
                       from itemCurrent in _itemCurrentBalanceService.GetAll().Where(x =>
                               x.ItemId == stockIn.ItemId
                               && x.ExpireDate ==
                               stockIn.ExpireDate &&
                               x.BatchNumber ==
                               stockIn.BatchNumber &&
                               x.ConsumerPrice ==
                               stockIn.ConsumerPrice
                               && x.BranchId ==
                               stockIn.StockInReturnHeader.BranchId
                               && x.ItemPackageId == stockIn.ItemPackageId)
                           .DefaultIfEmpty()
                       //from itemTotalBalance in totalBalance.Where(x =>
                       //        x.ItemId == stockIn.ItemId && x.BranchId == stockIn.StockInHeader.BranchId && x.ItemPackageId == stockIn.ItemPackageId)
                       //    .DefaultIfEmpty()
                       select new NewItemBalanceVM()
                       {
                           ItemId = stockIn.ItemId,
                           BranchId = stockIn.StockInHeader.BranchId,
                           ConsumerPrice = stockIn.ConsumerPrice,
                           ExpireDate = stockIn.ExpireDate,
                           BatchNumber = stockIn.BatchNumber,
                           Quantity = stockIn.Quantity.GetValueOrDefault() +
                                      stockIn.BonusQuantity.GetValueOrDefault(),
                           Price = stockIn.TotalPrice /
                                   (stockIn.Quantity.GetValueOrDefault() +
                                    stockIn.BonusQuantity.GetValueOrDefault()),
                           CostPrice = itemCost.CostValue,
                           CurrentBalance = itemCurrent.BalanceQuantity,
                           //TotalCurrentBalance = itemTotalBalance.TotQuantity,
                           TotalCurrentBalance = GetTotalCurrentBalance(stockIn.ItemId),
                           CostBaseId = itemCost.BaseId,
                           BalanceBaseId = itemCurrent.BaseId,
                           ItemPackageId = stockIn.ItemPackageId //---------->> fuck area
                       };


            return item.ToList();
        }

        public List<NewItemBalanceVM> GetStockOutRetForCurrentBalance(int id)
        {
            var totalBalance = from stkOut in _stockOutReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutReturnHeaderId == id)
                    .Select(y => new { y.ItemId, y.StockOutReturnHeader.BranchId, y.ItemPackageId }).Distinct()
                               from currBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
                                   .Where(x => x.ItemId == stkOut.ItemId && x.BranchId == stkOut.BranchId && x.ItemPackageId == stkOut.ItemPackageId)
                               group currBalance by new { currBalance.ItemId, currBalance.BranchId , currBalance.ItemPackageId }
                into g
                               select new
                               {
                                   ItemId = g.Key.ItemId,
                                   BranchId = g.Key.BranchId,
                                   TotQuantity = g.Sum(x => x.BalanceQuantity),
                                   ItemPackageId = g.Key.ItemPackageId
                               };


                     var item = from stockOut in _stockOutReturnDetailService.GetAll()
                    .Where(x => x.StockOutReturnHeaderId == id)
                       from itemCost in _itemCostService.GetAll().Where(x =>
                           x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId).DefaultIfEmpty()
                       from itemCurrent in _itemCurrentBalanceService.GetAll().Where(x =>
                               x.ItemId == stockOut.ItemId
                               && x.ExpireDate ==
                               stockOut.ExpireDate &&
                               x.BatchNumber ==
                               stockOut.BatchNumber &&
                               x.ConsumerPrice ==
                               stockOut.ConsumerPrice
                               && x.BranchId ==
                               stockOut.StockOutReturnHeader.BranchId
                               && x.ItemPackageId == stockOut.ItemPackageId)
                           .DefaultIfEmpty()
                       //from itemTotalBalance in totalBalance.Where(x =>
                       //        x.ItemId == stockOut.ItemId && x.BranchId == stockOut.StockOutHeader.BranchId && x.ItemPackageId == stockOut.ItemPackageId)
                       //    .DefaultIfEmpty()
                       select new NewItemBalanceVM()
                       {
                           ItemId = stockOut.ItemId,
                           BranchId = stockOut.StockOutHeader.BranchId,
                           ConsumerPrice = stockOut.ConsumerPrice,
                           ExpireDate = stockOut.ExpireDate,
                           BatchNumber = stockOut.BatchNumber,
                           Quantity = stockOut.Quantity.GetValueOrDefault() +
                                      stockOut.BonusQuantity.GetValueOrDefault(),
                           Price = stockOut.CostPrice,
                           CostPrice = itemCost.CostValue,
                           CurrentBalance = itemCurrent.BalanceQuantity,
                           //TotalCurrentBalance = itemTotalBalance.TotQuantity,
                           TotalCurrentBalance = GetTotalCurrentBalance(stockOut.ItemId),
                           CostBaseId = itemCost.BaseId,
                           BalanceBaseId = itemCurrent.BaseId,
                           ItemPackageId = stockOut.ItemPackageId //---------->> fuck area
                       };


            return item.ToList();
        }

    }
}