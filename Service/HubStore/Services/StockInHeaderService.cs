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
    public class StockInHeaderService : BaseService<StockInHeader>, IStockInHeaderService
    {

        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly ITransactionTypeService _transactionTypeService;


        public StockInHeaderService(IRepository<StockInHeader> repository, ITransactionTypeService transactionTypeService, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IPurchaseOrderHeaderService purchaseOrderHeaderService) : base(repository)
        {
            _transactionTypeService = transactionTypeService;
            _requestService = requestService;
            _supplierService = supplierService;
            _branchService = branchService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
        }

        public IQueryable<StockInResultVm> GetDirectStockInHeader(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(13, UserId);
            var stockIn = (from stockindata in dataTable.ToCollection<StockInResultVm>().AsQueryable()
                           join supplier in _supplierService.GetAll().AsQueryable() on stockindata.SupplierId equals supplier.BaseId
                           join branch in _branchService.GetAll().AsQueryable() on stockindata.BranchId equals branch.BaseId
                           select new StockInResultVm()
                           {
                               BaseId = stockindata.PurchaseOrderId,
                               SupplierId = supplier.BaseId,
                               SupplierName = supplier.Name_Arab,
                               DocDate = stockindata.DocDate,
                               EntryDate = stockindata.EntryDate,
                               PurchaseOrderId = stockindata.PurchaseOrderId,
                               IsDeleted = stockindata.IsDeleted,
                               Notes = stockindata.Notes,
                               RequestDefId = stockindata.RequestDefId,
                               RequestId = stockindata.RequestId,
                               Status = stockindata.Status,
                               Step = stockindata.Step,
                               StepName = stockindata.StepName,
                               StatusName = stockindata.StatusName,
                               BranchName = branch.Name_Arab
                           }).AsQueryable();
            return stockIn;
        }

        public StockInRequestVm GetRequestHeader(int id)
        {
            var header = (from stockIn in _requestService.Request_GetRequest(id, 3).ToCollection<StockInRequestVm>().ToList()
                          join supplier in _supplierService.GetAll().AsQueryable() on stockIn.SupplierId equals supplier.BaseId into result
                          from res in result.DefaultIfEmpty()
                          join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                          select new StockInRequestVm
                          {
                              DocDate = stockIn.DocDate,
                              EntryDate = stockIn.EntryDate,
                              SupplierId = res != null ? res.BaseId : (int?)null,
                              SupplierName = res != null ? res.Name_Arab : null,
                              Remarks = stockIn.Remarks,
                              PurchaseOrderId = stockIn.PurchaseOrderId,
                              BranchId = stockIn.BranchId,
                              Notes = stockIn.Notes,
                              BranchStockId = stockIn.BranchStockId,
                              ActionDate = stockIn.ActionDate,
                              ActionType = stockIn.ActionType,
                              Hide = stockIn.Hide,
                              IsDeleted = stockIn.IsDeleted,
                              UserDesc = stockIn.UserDesc,
                              DocHeaderId = stockIn.DocHeaderId,
                              InvoiceIssued = stockIn.InvoiceIssued,
                              TransferOrderId = stockIn.TransferOrderId,
                              TransactionTypeId = stockIn.TransactionTypeId,
                              StockOutHeaderId = stockIn.StockOutHeaderId
                          }).FirstOrDefault();
            return header;
        }

        public StockInRequestVm GetDirectRequestHeader(int id)
        {
            var header = (from stockIn in _requestService.Request_GetRequest(id, 25).ToCollection<StockInRequestVm>().ToList()
                          join supplier in _supplierService.GetAll().AsQueryable() on stockIn.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on stockIn.BranchId equals branch.BaseId
                          select new StockInRequestVm
                          {
                              DocDate = stockIn.DocDate,
                              EntryDate = stockIn.EntryDate,
                              SupplierId = stockIn.SupplierId,
                              SupplierName = supplier.Name_Arab,
                              Remarks = stockIn.Remarks,
                              PurchaseOrderId = stockIn.PurchaseOrderId,
                              BranchId = stockIn.BranchId,
                              Notes = stockIn.Notes,
                              BranchStockId = stockIn.BranchStockId,
                              ActionDate = stockIn.ActionDate,
                              ActionType = stockIn.ActionType,
                              Hide = stockIn.Hide,
                              IsDeleted = stockIn.IsDeleted,
                              UserDesc = stockIn.UserDesc,
                              DocHeaderId = stockIn.DocHeaderId,
                              InvoiceIssued = stockIn.InvoiceIssued
                          }).FirstOrDefault();
            return header;
        }

        public IQueryable<StockInHeaderDto> GetStockIneHeaderInDetail()
        {
            var data = from stock in _repository.GetAll().AsQueryable()
                       select new StockInHeaderDto
                       {
                           BaseId = stock.BaseId,
                           ReceiptId = stock.ReceiptId,
                           ReceiptTypeId = stock.ReceiptTypeId,
                           SupplierId = stock.SupplierId,
                           SupplierName = stock.Supplier.Name_Arab,
                           Notes = stock.Notes,
                           PurchaseOrderId = stock.PurchaseOrderId,
                           PurchaseOrderReceiptId = stock.PurchaseOrderHeader.ReceiptId,
                           DocDate = stock.DocDate,
                           IsDeleted = stock.IsDeleted,
                           BranchId = stock.BranchId,
                           BranchName = stock.Branch.Name_Arab,
                           InvoiceIssued = stock.InvoiceIssued,
                           TotalAddedDiscount = stock.TotalAddedDiscount,
                           TotalPrice = stock.TotalPrice,
                           TotalDiscount = stock.TotalDiscount,
                           TotalValue = stock.TotalValue,
                           VatValue = stock.VatValue,
                           NetValue = stock.NetValue,
                           DocHeaderId = stock.DocHeaderId
                       };
            return data;
        }
    }
}
