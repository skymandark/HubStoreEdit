using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;
namespace Service.HubStore.Services
{
    public class SellOrderHeaderService : BaseService<SellOrderHeader>, ISellOrderHeaderService
    {
        private readonly IMapper _mapper;
        private readonly IOrderStatusDefService _orderStatusDefService;
        private readonly IRequestService _requestService;
        private readonly IClientService _ClientService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;


        public SellOrderHeaderService(IRepository<SellOrderHeader> repository, IRequestService requestService, IClientService ClientService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IPackageService packageService, IMapper mapper, IOrderStatusDefService orderStatusDefService) : base(repository)

        {

            _mapper = mapper;
            _orderStatusDefService = orderStatusDefService;
            _ClientService = ClientService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _itemService = itemService;
            _packageService = packageService;
            _requestService = requestService;

        }

        public void AddNewHeader(SellOrderRequestVm orderVm, string userName, string ipAddress)
        {

            throw new NotImplementedException();
        }

        public List<SellOrderRequestVm> GetAllOrder()
        {
            throw new NotImplementedException();
        }

        public List<SellOrderRequestVm> GetAllOrderForIndex()
        {
            throw new NotImplementedException();
        }

        public SellOrderHeaderRequestReault GetRequestHeader(int id)
        {
            var Heder = (from order in _requestService.Request_GetRequest(id, 11).ToCollection<SellOrderHeaderRequestReault>().ToList()
                         join Client in _ClientService.GetAll().AsQueryable() on order.ClientId equals Client.BaseId
                         select new SellOrderHeaderRequestReault
                         {

                             ShipmentTypeId = order.ShipmentTypeId,
                             Closed = order.Closed,
                             CreditPayment = order.CreditPayment,
                             ClientId = order.ClientId,
                             DeliveryDate = order.DeliveryDate,
                             DocDate = order.DocDate,
                             DueDate = order.DueDate,
                             EntryDate = order.EntryDate,
                             InvoiceId = order.InvoiceId,
                             NetValue = order.NetValue,
                             Reference = order.Reference,
                             PaymentPeriodDays = order.PaymentPeriodDays,
                             RemarksArab = order.RemarksArab,
                             RemarksEng = order.RemarksEng,
                             StatusId = order.StatusId,
                             TotalValue = order.TotalValue,
                             VatPercent = order.VatPercent,
                             ClientName = Client.NameArab,
                             VatValue = order.VatValue,
                             IsRevised = order.IsRevised,
                             ClientDelegate = order.ClientDelegate,
                             BranchId = order.BranchId

                         }).FirstOrDefault();
            return Heder;
        }

        public IQueryable<SellOrderHeaderDto> GetSellOrderDetail()
        {
            throw new NotImplementedException();
        }

        public IQueryable<SellOrderHeaderForStockOutDto> GetSellOrderForStockOut(int clientId)
        {
            var data = _repository.GetAll().AsQueryable().Where(w => w.ClientId == clientId && w.StatusId == 1).Select(x => new SellOrderHeaderForStockOutDto
            {
                BaseId = x.BaseId,
                Reference = x.Reference,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                TotalValue = x.TotalValue,
                DocDate = x.DocDate,
                RemarksArab = x.RemarksArab,
                ClientId = x.ClientId,
                Closed = x.Closed,
                ClientName = x.Client.NameArab,
                DeliveryDate = x.DeliveryDate,
                StatusId = x.StatusId
            });
            return data;
        }

        IQueryable<SellOrderReportIndexVm> ISellOrderHeaderService.GetSellOrderDetail()
        {
            var data = from oder in _repository.GetAll().AsQueryable()
                       join orderStatus in _orderStatusDefService.GetAll().AsQueryable() on oder.OrdersStatusDefId equals
                           orderStatus.BaseId into orderStatusList
                       from orderStatus in orderStatusList.DefaultIfEmpty()
                       select new SellOrderReportIndexVm()
                       {
                           BaseId = oder.BaseId,
                           ReceiptId = oder.ReceiptId,
                           ReceiptTypeId = oder.ReceiptTypeId,
                           BranchId = oder.BranchId,
                           BranchName = oder.Branch.Name_Arab,
                           BranchStockId = oder.BranchStockId,
                           DocDate = oder.DocDate,
                           ClientId = oder.ClientId,
                           EntryDate = oder.EntryDate,
                           ClientName = oder.Client.NameArab,
                           //InvoiceId = x.InvoiceId,
                           RemarksEng = oder.RemarksEng,
                           VatPercent = oder.VatPercent,
                           RemarksArab = oder.RemarksArab,
                           StatusId = oder.StatusId,
                           NetAfterTax = oder.NetValue,
                           ShipmentTypeId = oder.ShipmentTypeId,
                           StatusName = oder.Status.NameArab,
                           BranchStockName = oder.BranchStock.NameArab,
                           Closed = oder.Closed,
                           CreditPayment = oder.CreditPayment,
                           DeliveryDate = oder.DeliveryDate,
                           DueDate = oder.DueDate,
                           Reference = oder.Reference,
                           PaymentPeriodDays = oder.PaymentPeriodDays,
                           ShipmentTypeName = oder.ShipmentType.NameArab,
                           OrderStatusName = orderStatus.StateName,
                           TotalAddedDiscount = oder.TotalAddedDiscount,
                           TotalPrice = oder.TotalPrice,
                           TotalDiscount = oder.TotalDiscount,
                           TotalValue = oder.TotalValue,
                           VatValue = oder.VatValue,
                           NetValue = oder.NetValue
                       };

            return data;
        }

        public IQueryable<SellOrderHeaderRequestReault> GetSellOrderRequestList(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(6, UserId);
            var result = (from order in dataTable.ToCollection<SellOrderHeaderRequestReault>().AsQueryable()
                          join Client_d in _ClientService.GetAll().AsQueryable() on order.ClientId equals Client_d.BaseId
                          join shipmentType_d in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals shipmentType_d.BaseId
                          join orderStatus in _orderStatusDefService.GetAll().AsQueryable() on order.OrdersStatusDefId equals orderStatus.BaseId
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
                              IsDeficient = order.IsDeficient,
                              OrderStatusName = orderStatus.StateName
                          }).AsQueryable();
            return result;
        }


        public IQueryable<SellOrderVm> GetSellOrders()
        {
            var sellOrders = _repository.GetAll().AsQueryable().Select(x => new SellOrderVm()
            {
                ReceiptId = x.ReceiptId,
                BaseId = x.BaseId,
                Reference = x.Reference,
                ClientName = x.Client.NameArab,
                ClientId = x.ClientId,
                DocDate = x.DocDate,
                DeliveryDate = x.DeliveryDate,
                BranchName = x.Branch.Name_Arab,
                ShipmentTypeName = x.ShipmentType.NameArab,
                EntryDate = x.EntryDate,
                TotalValue = x.TotalValue,
                BranchId = x.BranchId,
                BranchStockId = x.BranchStockId,
                StatusId = x.StatusId,
                RemarksArab = x.RemarksArab,
                BranchClassificationId = x.Branch.BranchClassificationId
            }).AsQueryable();
            return sellOrders;
        }
    }
}
