using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class PurchaseOrderReturnHeaderService : BaseService<PurchaseOrderReturnHeader>, IPurchaseOrderReturnHeaderService
    {
        private readonly IMapper _mapper;
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IBranchStockService _branchStockService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;

        public PurchaseOrderReturnHeaderService(IRepository<PurchaseOrderReturnHeader> repository, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IBranchStockService branchStockService, IItemService itemService, IPackageService packageService, IMapper mapper, IPurchaseOrderHeaderService purchaseOrderHeaderService) : base(repository)
        {
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _mapper = mapper;
            _supplierService = supplierService;
            _branchService = branchService;
            _branchStockService = branchStockService;
            _itemService = itemService;
            _packageService = packageService;
            _requestService = requestService;
        }

        public IQueryable<RequestPurchaseOrderReturnHeaderListResultVm> GetPurchaseOrderReturnRequestList(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(4, UserId);
            var result = (from po in dataTable.ToCollection<RequestPurchaseOrderReturnHeaderListResultVm>().AsQueryable()
                          join supplier in _supplierService.GetAll().AsQueryable() on po.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                          //join branchStock in _branchStockService.GetAll().AsQueryable() on po.BranchStockId equals branchStock.BaseId into myBranchStock
                          //from branchStock in myBranchStock.DefaultIfEmpty()
                          select new RequestPurchaseOrderReturnHeaderListResultVm
                          {
                              BranchId = po.BranchId,
                              BranchStockId = po.BranchStockId,
                              DocDate = po.DocDate,
                              EntryDate = po.EntryDate,
                              IsDeleted = po.IsDeleted,
                              LastStatus = po.LastStatus,
                              LastStep = po.LastStep,
                              PurchaseOrderId = po.PurchaseOrderId,
                              Reference = po.Reference,
                              Remarks = po.Remarks,
                              RequestDefId = po.RequestDefId,
                              RequestId = po.RequestId,
                              Status = po.Status,
                              StatusName = po.StatusName,
                              Step = po.Step,
                              StepName = po.StepName,
                              SupplierId = po.SupplierId,
                              UserId = po.UserId,
                              BranchName = branch.Name_Arab,
                              //BranchStockName=branchStock.NameArab ?? "",
                              SupplierName = supplier.Name_Arab,
                              Claimed = po.Claimed
                          }).AsQueryable();
            return result;
        }

        public PurchaseOrderReturnHeaderRequest GetRequestHeader(int id)
        {
            var Heder = (from po in _requestService.Request_GetRequest(id, 7).ToCollection<PurchaseOrderReturnHeaderRequest>().ToList()
                         join supplier in _supplierService.GetAll().AsQueryable() on po.SupplierId equals supplier.BaseId
                         join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                         //join branchStock in _branchStockService.GetAll().AsQueryable() on po.BranchStockId equals branchStock.BaseId
                         select new PurchaseOrderReturnHeaderRequest
                         {
                             BranchId = po.BranchId,
                             BranchStockId = po.BranchStockId,
                             DocDate = po.DocDate,
                             EntryDate = po.EntryDate,
                             IsDeleted = po.IsDeleted,
                             PurchaseOrderId = po.PurchaseOrderId,
                             Reference = po.Reference,
                             Remarks = po.Remarks,
                             SupplierId = po.SupplierId,
                             BranchName = branch.Name_Arab,
                             SupplierName = supplier.Name_Arab,
                             Claimed = po.Claimed,
                             ReturnReasonId = po.ReturnReasonId
                             //BranchStockName= branchStock.NameArab
                         }).FirstOrDefault();
            return Heder;
        }

        public IQueryable<PoReturnHeaderDto> GetPoReturnHeaderInDetail()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new PoReturnHeaderDto()
            {
                BaseId = x.BaseId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.Name_Arab,
                Remarks = x.Remarks,
                PurchaseOrderId = x.PurchaseOrderId,
                DocDate = x.DocDate,
                IsDeleted = x.IsDeleted,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                Reference = x.Reference,
                Claimed = x.Claimed
            }).AsQueryable();
            return data;
        }

        public PurchaseOrderReturnVm GetPurchaseOrderReturnHeader(int PurchaseOrderId, int supplierId)
        {

            var returnJoin = (from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == PurchaseOrderId)
                              join returnHeader in _repository.GetAll().AsQueryable() on purchaseOrder.BaseId equals returnHeader.PurchaseOrderId
                              join branch in _branchService.GetAll().AsQueryable() on purchaseOrder.BranchId equals branch.BaseId
                              join supplier in _supplierService.GetAll().AsQueryable() on purchaseOrder.SupplierId equals supplier.BaseId
                              where purchaseOrder.SupplierId == supplierId && returnHeader.Claimed == false
                              select new PurchaseOrderReturnVm
                              {
                                  BaseId = returnHeader.BaseId,
                                  BranchId = returnHeader.BranchId,
                                  BranchName = branch.Name_Arab,
                                  PurchaseOrderId = returnHeader.PurchaseOrderId,
                                  SupplierId = returnHeader.SupplierId,
                                  SupplierName = supplier.Name_Arab,
                                  DocDate = returnHeader.DocDate,
                                  EntryDate = returnHeader.EntryDate,
                                  Reference = returnHeader.Reference,
                                  Remarks = returnHeader.Remarks,

                              }).FirstOrDefault();
            return returnJoin;

        }
    }
}
