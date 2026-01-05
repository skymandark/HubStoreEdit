using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class SupplierInvoiceHeaderService : BaseService<SupplierInvoiceHeader>, ISupplierInvoiceHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IBranchService _branchService;

        public SupplierInvoiceHeaderService(IRepository<SupplierInvoiceHeader> repository, IRequestService requestService, ISupplierService supplierService, IPurchaseOrderHeaderService purchaseOrderHeaderService , IBranchService branchService) : base(repository)
        {
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _branchService = branchService;
            _requestService = requestService;
            _supplierService = supplierService;
        }

        public IQueryable<InvoiceResultVm> GetInvoiceForHeader(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(3, UserId);
            var stockIn = (from invoice in dataTable.ToCollection<InvoiceResultVm>().AsQueryable()
                           join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier.BaseId
                           join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on invoice.PurchaseOrderId equals po.BaseId into result
                           from res in result.DefaultIfEmpty()
                           select new InvoiceResultVm()
                           {
                               POReceiptId = res != null ? res.ReceiptId : 0,
                               BaseId = invoice.PurchaseOrderId,
                               SupplierId = supplier.BaseId,
                               SupplierName = supplier.Name_Arab,
                               DocDate = invoice.DocDate,
                               EntryDate = invoice.EntryDate,
                               PurchaseOrderId = invoice.PurchaseOrderId,
                               IsDeleted = invoice.IsDeleted,
                               Notes = invoice.Notes,
                               RequestDefId = invoice.RequestDefId,
                               RequestId = invoice.RequestId,
                               Status = invoice.Status,
                               Step = invoice.Step,
                               StepName = invoice.StepName,
                               StatusName = invoice.StatusName,
                               Claimed = invoice.Claimed
                           }).AsQueryable();
            return stockIn;
        }

        public InvoiceVm GetRequestHeader(int id)
        {
            var header = (from invoice in _requestService.Request_GetRequest(id, 5).ToCollection<InvoiceVm>().ToList()
                          join supplier in _supplierService.GetAll().AsQueryable() on invoice.SupplierId equals supplier.BaseId
                          select new InvoiceVm
                          {
                              DocDate = invoice.DocDate,
                              EntryDate = invoice.EntryDate,
                              SupplierId = invoice.SupplierId,
                              SupplierName = supplier.Name_Arab,
                              Remarks = invoice.Remarks,
                              Reference = invoice.Reference,
                              PurchaseOrderId = invoice.PurchaseOrderId,
                              Claimed = invoice.Claimed,
                              DocHeaderId = invoice.DocHeaderId,
                              ReceiveDate = invoice.ReceiveDate,
                              DueDate = invoice.DueDate,
                              DueDaysNumber = invoice.DueDate == null ? (int?)null : (invoice.DueDate - invoice.ReceiveDate).GetValueOrDefault().Days
                          }).FirstOrDefault();
            return header;
        }

        public IQueryable<SupplierInvoiceHeaderDto> GetSupplierInvoiceHeaderInDetail()
        {
            var data = from invoiceHeader in _repository.GetAll().AsQueryable()
                join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                join purchaseOrderHeader in _purchaseOrderHeaderService.GetAll().AsQueryable() on invoiceHeader.PurchaseOrderId equals purchaseOrderHeader.BaseId into purchaseOrderHeaderList
                from purchaseOrderHeader in purchaseOrderHeaderList.DefaultIfEmpty()
                select new SupplierInvoiceHeaderDto
            {
                BaseId = invoiceHeader.BaseId,
                SupplierId = invoiceHeader.SupplierId,
                SupplierName = invoiceHeader.Supplier.Name_Arab,
                Reference = invoiceHeader.Reference,
                Remarks = invoiceHeader.Remarks,
                PurchaseOrderId = invoiceHeader.PurchaseOrderId,
                PurchaseOrderReceiptId = purchaseOrderHeader.ReceiptId,
                DocDate = invoiceHeader.DocDate,
                IsDeleted = invoiceHeader.IsDeleted,
                Claimed = invoiceHeader.Claimed,
                ReceiptId = invoiceHeader.ReceiptId,
                ReceiptTypeId = invoiceHeader.ReceiptTypeId,
                BranchId = invoiceHeader.BranchId,
                BranchName = branch.Name_Arab,
                TotalAddedDiscount = invoiceHeader.TotalAddedDiscount,
                TotalPrice = invoiceHeader.TotalPrice,
                TotalDiscount = invoiceHeader.TotalDiscount,
                TotalValue = invoiceHeader.TotalValue,
                VatValue = invoiceHeader.VatValue,
                NetValue = invoiceHeader.NetValue
                };
            return data;
        }
        public SupplierInvoiceHeaderDto ReadInvoiceHeader(int purchaseOrderId, int supplierId)
        {
            var invoiceJoin = (from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                               join invoiceHeader in _repository.GetAll().AsQueryable() on purchaseOrder.BaseId equals invoiceHeader.PurchaseOrderId
                               join supplier in _supplierService.GetAll().AsQueryable() on invoiceHeader.SupplierId equals supplier.BaseId
                               where purchaseOrder.SupplierId == supplierId && invoiceHeader.Claimed == false

                               select new SupplierInvoiceHeaderDto
                               {
                                   BaseId = invoiceHeader.BaseId,
                                   SupplierId = invoiceHeader.SupplierId,
                                   SupplierName = supplier.Name_Arab,
                                   DocDate = invoiceHeader.DocDate,
                                   Reference = invoiceHeader.Reference,
                                   EntryDate = invoiceHeader.EntryDate,
                                   PurchaseOrderId = invoiceHeader.PurchaseOrderId

                               }).FirstOrDefault();
            return invoiceJoin;
        }

    }
}
