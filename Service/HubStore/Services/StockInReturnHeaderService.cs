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
    public class StockInReturnHeaderService : BaseService<StockInReturnHeader>, IStockInReturnHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;


        public StockInReturnHeaderService(IRepository<StockInReturnHeader> repository, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IPurchaseOrderHeaderService purchaseOrderHeaderService) : base(repository)
        {

            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _requestService = requestService;
            _supplierService = supplierService;
            _branchService = branchService;
        }

        public IQueryable<StockInReturnListType> GetStockInReturnRequestList(string userId)
        {
            var dataTable = _requestService.Request_GetRequestList(11, userId);
            var result = (from stockInReturn in dataTable.ToCollection<StockInReturnListType>().AsQueryable()
                          join supplier in _supplierService.GetAll().AsQueryable() on stockInReturn.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on stockInReturn.BranchId equals branch.BaseId
                          select new StockInReturnListType
                          {
                              BranchId = stockInReturn.BranchId,
                              BranchStockId = stockInReturn.BranchStockId,
                              DocDate = stockInReturn.DocDate,
                              EntryDate = stockInReturn.EntryDate,
                              IsDeleted = stockInReturn.IsDeleted,
                              LastStatus = stockInReturn.LastStatus,
                              LastStep = stockInReturn.LastStep,
                              Reference = stockInReturn.Reference,
                              Remarks = stockInReturn.Remarks,
                              RequestDefId = stockInReturn.RequestDefId,
                              RequestId = stockInReturn.RequestId,
                              Status = stockInReturn.Status,
                              StatusName = stockInReturn.StatusName,
                              Step = stockInReturn.Step,
                              StepName = stockInReturn.StepName,
                              SupplierId = stockInReturn.SupplierId,
                              UserId = stockInReturn.UserId,
                              BranchName = branch.Name_Arab,
                              SupplierName = supplier.Name_Arab,
                              TotalValue = stockInReturn.TotalValue,
                              BranchStockName = stockInReturn.BranchStockName,

                          }).AsQueryable();
            return result;
        }

        public StockInReturnHeaderVm GetRequestHeader(int id)
        {

            var header = (from si in _requestService.Request_GetRequest(id, 21).ToCollection<StockInReturnHeaderVm>().ToList()
                          join supplier in _supplierService.GetAll().AsQueryable() on si.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on si.BranchId equals branch.BaseId
                          select new StockInReturnHeaderVm
                          {
                              BranchId = si.BranchId,
                              BranchStockId = si.BranchStockId,
                              DocDate = si.DocDate,
                              EntryDate = si.EntryDate,
                              IsDeleted = si.IsDeleted,
                              Reference = si.Reference,
                              Remarks = si.Remarks,
                              SupplierId = si.SupplierId,
                              BranchName = branch.Name_Arab,
                              SupplierName = supplier.Name_Arab,
                              TotalValue = si.TotalValue,
                              UserDesc = si.UserDesc,
                              Notes = si.Notes,
                              ReturnReasonId = si.ReturnReasonId
                          }).FirstOrDefault();
            return header;
        }

        public StockInReturnHeaderVm GetStockInReturnHeaderById(int id)
        {
            var header = (from si in _repository.GetAll().AsQueryable()
                          join supplier in _supplierService.GetAll().AsQueryable() on si.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on si.BranchId equals branch.BaseId
                          where si.BaseId == id
                          select new StockInReturnHeaderVm
                          {
                              BaseId = si.BaseId,
                              BranchId = si.BranchId,
                              BranchStockId = si.BranchStockId,
                              DocDate = si.DocDate,
                              EntryDate = si.EntryDate,
                              IsDeleted = si.IsDeleted,
                              Reference = si.Reference,
                              Remarks = si.Remarks,
                              SupplierId = si.SupplierId,
                              BranchName = branch.Name_Arab,
                              SupplierName = supplier.Name_Arab,
                              TotalValue = si.TotalValue,
                              UserDesc = si.UserDesc,
                              Notes = si.Notes,
                              IsClosed = si.IsClosed,
                              TotalPrice = si.TotalPrice,
                              NetValue = si.NetValue,
                              VatValue = si.VatValue,
                              TotalAddedDiscount = si.TotalAddedDiscount,
                              ReceiptId = si.ReceiptId,
                              Claimed = si.Claimed,
                              TotalDiscount = si.TotalDiscount,
                              ReceiptTypeId = si.ReceiptTypeId,
                              ReturnReasonId = si.ReturnReasonId
                          }).FirstOrDefault();
            return header;
        }

        public IQueryable<StockInReturnHeaderVm> GetStockInReturnHeader()
        {
            var header = (from si in _repository.GetAll().AsQueryable()
                          join supplier in _supplierService.GetAll().AsQueryable() on si.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on si.BranchId equals branch.BaseId
                          select new StockInReturnHeaderVm
                          {
                              BaseId = si.BaseId,
                              ReceiptId = si.ReceiptId,
                              ReceiptTypeId = si.ReceiptTypeId,
                              BranchId = si.BranchId,
                              BranchStockId = si.BranchStockId,
                              DocDate = si.DocDate,
                              EntryDate = si.EntryDate,
                              IsDeleted = si.IsDeleted,
                              Reference = si.Reference,
                              Remarks = si.Remarks,
                              SupplierId = si.SupplierId,
                              BranchName = branch.Name_Arab,
                              SupplierName = supplier.Name_Arab,
                              UserDesc = si.UserDesc,
                              Notes = si.Notes,
                              IsClosed = si.IsClosed,
                              TotalAddedDiscount = si.TotalAddedDiscount,
                              TotalPrice = si.TotalPrice,
                              TotalDiscount = si.TotalDiscount,
                              TotalValue = si.TotalValue,
                              VatValue = si.VatValue,
                              NetValue = si.NetValue
                          }).AsQueryable();
            return header;
        }

        public StockInReturnHeaderVm GetStockInReturnHeader(int PurchaseOrderId, int supplierId)
        {
            var returnStockInJoin = (from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable()
                                     join returnHeader in _repository.GetAll().AsQueryable() on purchaseOrder.SupplierId equals returnHeader.SupplierId
                                     join supplier in _supplierService.GetAll().AsQueryable() on returnHeader.SupplierId equals supplier.BaseId join branch in _branchService.GetAll().AsQueryable() on returnHeader.BranchId equals branch.BaseId
                                     where purchaseOrder.SupplierId == supplierId && returnHeader.Claimed == false

                                     select new StockInReturnHeaderVm
                                     {
                                         DocDate = returnHeader.DocDate,
                                         SupplierId = returnHeader.SupplierId,
                                         SupplierName =supplier.Name_Arab,
                                         BaseId = returnHeader.BaseId,
                                         BranchId = returnHeader.BranchId,
                                         BranchName = branch.Name_Arab,
                                         EntryDate = returnHeader.EntryDate,
                                         Reference =returnHeader.Reference,
                                         Remarks = returnHeader.Remarks

                                     }).FirstOrDefault();

            return returnStockInJoin;
        }
    }
}
