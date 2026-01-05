using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class SupplierClaimHeaderService : BaseService<SupplierClaimHeader>, ISupplierClaimHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly IBranchService _branchService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IReturnReasonService _returnReasonService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;

        public SupplierClaimHeaderService(IRepository<SupplierClaimHeader> repository, IRequestService requestService, ISupplierService supplierService, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, IBranchService branchService,IStockInReturnHeaderService stockInReturnHeaderService,IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService,IReturnReasonService returnReasonService,IPurchaseOrderHeaderService purchaseOrderHeaderService) : base(repository)
        {
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _returnReasonService = returnReasonService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _branchService = branchService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _requestService = requestService;
            _supplierService = supplierService;
        }

        public IQueryable<SupplierClaimResultList> GetSupplierClaimForHeader(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(5, UserId);
            var stockIn = (from claim in dataTable.ToCollection<SupplierClaimResultList>().AsQueryable()
                           join supplier in _supplierService.GetAll().AsQueryable() on claim.SupplierId equals supplier.BaseId
                           select new SupplierClaimResultList()
                           {
                               SupplierId = supplier.BaseId,
                               SupplierName = supplier.Name_Arab,
                               DocDate = claim.DocDate,
                               EntryDate = claim.EntryDate,
                               IsClosed = claim.IsClosed,
                               Notes = claim.Notes,
                               RequestDefId = claim.RequestDefId,
                               RequestId = claim.RequestId,
                               Status = claim.Status,
                               Step = claim.Step,
                               StepName = claim.StepName,
                               StatusName = claim.StatusName,
                               InvoiceTotal = claim.InvoiceTotal,
                               ReturnTotal = claim.ReturnTotal,
                               ReturnStockTotal = claim.ReturnStockTotal,
                               DeductionTotal = claim.DeductionTotal,
                               TotalAfterDeduction = claim.TotalAfterDeduction
                           }).AsQueryable();
            return stockIn;
        }

        public SupplierClaimHeaderDto GetRequestHeader(int id)
        {
            var header = (from claim in _requestService.Request_GetRequest(id, 9).ToCollection<SupplierClaimHeaderDto>().ToList()
                          join supplier in _supplierService.GetAll().AsQueryable() on claim.SupplierId equals supplier.BaseId
                          select new SupplierClaimHeaderDto
                          {
                              DocDate = claim.DocDate,
                              EntryDate = claim.EntryDate,
                              SupplierId = claim.SupplierId,
                              SupplierName = supplier.Name_Arab,
                              Remarks = claim.Remarks,
                              ReturnTotal = claim.ReturnTotal,
                              DeductionTotal = claim.DeductionTotal,
                              InvoiceTotal = claim.InvoiceTotal,
                              TotalAfterDeduction = claim.TotalAfterDeduction,
                              ReturnStockTotal = claim.ReturnStockTotal,
                              DocHeaderId = claim.DocHeaderId
                          }).FirstOrDefault();
            return header;
        }

        public IQueryable<SupplierClaimHeaderDto> GetSupplierClaimHeaderInDetail()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new SupplierClaimHeaderDto()
            {
                BaseId = x.BaseId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.Name_Arab,
                Remarks = x.Remarks,
                DocDate = x.DocDate,
                ReturnTotal = x.ReturnTotal.GetValueOrDefault(),
                DeductionTotal = x.DeductionTotal.GetValueOrDefault(),
                TotalAfterDeduction = x.TotalAfterDeduction.GetValueOrDefault(),
                InvoiceTotal = x.InvoiceTotal.GetValueOrDefault(),
                IsClosed = x.IsClosed,
                ReturnStockTotal = x.ReturnStockTotal.GetValueOrDefault()
            }).AsQueryable();
            return data;
        }

        public SupplierClaimDimmedVm GetDimmedData(int DocId, int TransactionTypeId)
        {

            var Data = new SupplierClaimDimmedVm();
            if (TransactionTypeId == 1)
            {
                 Data = (from supInvoice in _supplierInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == DocId)
                           join supplier in _supplierService.GetAll().AsQueryable() on supInvoice.SupplierId equals supplier.BaseId
                           join branch in _branchService.GetAll().AsQueryable() on supInvoice.BranchId equals branch.BaseId
                           join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on supInvoice.PurchaseOrderId equals po.BaseId

                           select new SupplierClaimDimmedVm
                           {
                               PoReceiptId = po.ReceiptId,
                               BaseId = supInvoice.BaseId,
                               BranchId = supInvoice.BranchId,
                               BranchName = branch.Name_Arab,
                               DocDate = supInvoice.DocDate,
                               EntryDate = supInvoice.EntryDate.GetValueOrDefault(),
                               PurchaseOrderId = supInvoice.PurchaseOrderId,
                               Reference = supInvoice.Reference,
                               Remarks = supInvoice.Remarks,
                               SupplierId = supInvoice.SupplierId,
                               SupplierName = supplier.Name_Arab
                           }).FirstOrDefault();

            }

            else if (TransactionTypeId == 2)
            {
                Data = (from stockInRet in _stockInReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == DocId)
                        join supplier in _supplierService.GetAll().AsQueryable() on stockInRet.SupplierId equals supplier.BaseId
                        join branch in _branchService.GetAll().AsQueryable() on stockInRet.BranchId equals branch.BaseId
                        join reason in _returnReasonService.GetAll().AsQueryable() on stockInRet.ReturnReasonId equals reason.BaseId
                        select new SupplierClaimDimmedVm
                        {
                            BaseId = stockInRet.BaseId,
                            BranchId = stockInRet.BranchId,
                            BranchName = branch.Name_Arab,
                            DocDate = stockInRet.DocDate,
                            EntryDate = stockInRet.EntryDate.GetValueOrDefault(),
                            Reference = stockInRet.Reference,
                            Remarks = stockInRet.Remarks,
                            SupplierId = stockInRet.SupplierId,
                            SupplierName = supplier.Name_Arab,
                            ReasonId = stockInRet.ReturnReasonId.GetValueOrDefault(),
                            ReasonName = reason.NameArab

                        }).FirstOrDefault();

            }

            else if (TransactionTypeId == 3)
            {
                Data = (from poRet in _purchaseOrderReturnHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == DocId)
                        join supplier in _supplierService.GetAll().AsQueryable() on poRet.SupplierId equals supplier.BaseId
                        join branch in _branchService.GetAll().AsQueryable() on poRet.BranchId equals branch.BaseId
                        join reason in _returnReasonService.GetAll().AsQueryable() on poRet.ReturnReasonId equals reason.BaseId
                        join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on poRet.PurchaseOrderId equals po.BaseId
                        select new SupplierClaimDimmedVm
                        {
                            PoReceiptId = po.ReceiptId,
                            BaseId = poRet.BaseId,
                            BranchId = poRet.BranchId,
                            BranchName = branch.Name_Arab,
                            DocDate = poRet.DocDate,
                            EntryDate = poRet.EntryDate.GetValueOrDefault(),
                            PurchaseOrderId = poRet.PurchaseOrderId,
                            Reference = poRet.Reference,
                            Remarks = poRet.Remarks,
                            SupplierId = poRet.SupplierId,
                            SupplierName = supplier.Name_Arab,
                            ReasonId = poRet.ReturnReasonId.GetValueOrDefault(),
                            ReasonName = reason.NameArab
                        }).FirstOrDefault();

            }

            return Data;
        }
    }
}
