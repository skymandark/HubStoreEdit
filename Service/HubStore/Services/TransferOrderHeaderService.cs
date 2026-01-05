using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class TransferOrderHeaderService : BaseService<TransferOrderHeader>, ITransferOrderHeaderService
    {

        private readonly IRequestService _requestService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IItemService _itemService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IItemCostService _itemCostService;


        public TransferOrderHeaderService(IRepository<TransferOrderHeader> repository, IRequestService requestService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IItemCurrentBalanceService itemCurrentBalanceService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IStockInHeaderService stockInHeaderService, IItemCostService itemCostService) : base(repository)
        {
            _itemCostService = itemCostService;
            _stockInHeaderService = stockInHeaderService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _itemService = itemService;
            _shipmentTypeService = shipmentTypeService;
            _branchService = branchService;
            _requestService = requestService;
            _repository = repository;
        }


        public IQueryable<RequestTransferOrderHeaderDto> GetTransferOrderRequestList(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(12, UserId);
            var result = (from transferOrder in dataTable.ToCollection<RequestTransferOrderHeaderDto>().AsQueryable()
                          from Tobranch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == transferOrder.ToBranchId).DefaultIfEmpty()
                          from Frombranch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == transferOrder.FromBranchId).DefaultIfEmpty()
                          from shipmentType in _shipmentTypeService.GetAll().AsQueryable().Where(x => x.BaseId == transferOrder.ShipmentTypeId)
                          select new RequestTransferOrderHeaderDto
                          {
                              ToBranchId = transferOrder.ToBranchId,
                              Closed = transferOrder.Closed,
                              DocDate = transferOrder.DocDate,
                              EntryDate = transferOrder.EntryDate,
                              LastStatus = transferOrder.LastStatus,
                              LastStep = transferOrder.LastStep,
                              Reference = transferOrder.Reference,
                              RequestDefId = transferOrder.RequestDefId,
                              RequestId = transferOrder.RequestId,
                              Status = transferOrder.Status,
                              Step = transferOrder.Step,
                              UserId = transferOrder.UserId,
                              ToBranchName = Tobranch.Name_Arab,
                              FromBranchName = Frombranch.Name_Arab,
                              StepName = transferOrder.StepName,
                              StatusName = transferOrder.StatusName,
                              ShipmentTypeId = transferOrder.ShipmentTypeId,
                              ShipmentTypeName = shipmentType.NameArab
                          }).AsQueryable();
            return result;
        }

        public IQueryable<TransferOrderHeaderVm> GetAllTransferOrder()
        {
            var data =
                from transfer in _repository.GetAll().AsQueryable()
                from fromBranch in _branchService.GetAll().AsQueryable().Where(s => s.BaseId == transfer.FromBranchId)
                    .DefaultIfEmpty()
                from toBranch in _branchService.GetAll().AsQueryable().Where(s => s.BaseId == transfer.ToBranchId)
                    .DefaultIfEmpty()
                select new TransferOrderHeaderVm
                {
                    BaseId = transfer.BaseId,
                    ReceiptId = transfer.ReceiptId,
                    ReceiptTypeId = transfer.ReceiptTypeId,
                    ReceiptTypeName = transfer.ReceiptType.NameArab,
                    ShipmentTypeId = transfer.ShipmentTypeId,
                    ActionDate = transfer.ActionDate,
                    DocDate = transfer.DocDate,
                    EntryDate = transfer.EntryDate,
                    ShipmentTypeName = transfer.ShipmentType.NameArab,
                    Closed = transfer.Closed,
                    FromBranchId = transfer.FromBranchId,
                    FromBranchName = fromBranch.Name_Arab,
                    ToBranchId = transfer.ToBranchId,
                    TransferOrderStatusId = transfer.TransferOrderStatusId,
                    TransferOrderStatusName = transfer.TransferOrderStatus.NameEng,
                    Reference = transfer.Reference,
                    Remarks = transfer.Remarks,
                    ToBranchName = toBranch.Name_Arab,
                    UserDesc = transfer.UserDesc,
                    DocHeaderId = transfer.DocHeaderId,
                    IsDeleted = transfer.IsDeleted

                };

            return data;
        }

        public TransferOrderHeaderVm GetTransferOrderById(int id)
        {
            return GetAllTransferOrder().FirstOrDefault(s => s.BaseId == id);
        }



        public RequestTransferOrderHeaderDto GetRequestHeader(int id)
        {
            var Heder = (from order in _requestService.Request_GetRequest(id, 23).ToCollection<RequestTransferOrderHeaderDto>().ToList()
                         select new RequestTransferOrderHeaderDto
                         {

                             ShipmentTypeId = order.ShipmentTypeId,
                             Closed = order.Closed,
                             DocDate = order.DocDate,
                             EntryDate = order.EntryDate,
                             Reference = order.Reference,
                             ToBranchId = order.ToBranchId,
                             FromBranchId = order.FromBranchId,
                             Notes = order.Notes

                         }).FirstOrDefault();
            return Heder;
        }

        public IQueryable<RequestTransferOrderHeaderDto> GetUnSpentOrders(int FromBranchId)
        {
            var data = from transferHeader in _repository.GetAll().AsQueryable().Where(x => x.FromBranchId == FromBranchId)
                       from Frombranch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == transferHeader.FromBranchId)
                       from ToBranch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == transferHeader.ToBranchId)
                       from shipment in _shipmentTypeService.GetAll().AsQueryable().Where(x => x.BaseId == transferHeader.ShipmentTypeId)
                       select new RequestTransferOrderHeaderDto
                       {
                           BaseId = transferHeader.BaseId,
                           TransferReceiptId = transferHeader.ReceiptId,
                           DocDate = transferHeader.DocDate,
                           ToBranchId = ToBranch.BaseId,
                           ToBranchName = ToBranch.Name_Arab,
                           ShipmentTypeName = shipment.NameArab,
                           FromBranchId = Frombranch.BaseId,
                           FromBranchName = Frombranch.Name_Arab,
                           Notes = transferHeader.Notes,
                           TransferOrderStatusId= transferHeader.TransferOrderStatusId
                       };
            return data;
        }


    }
}
