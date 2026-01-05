using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class PurchaseOrderHeaderService : BaseService<PurchaseOrderHeader>, IPurchaseOrderHeaderService
    {
        private readonly IMapper _mapper;
        private readonly IRequestService _requestService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IReceiptTypeService _receiptTypeService;
        private readonly IBranchClassificationService _branchClassificationService;

        public PurchaseOrderHeaderService(IRepository<PurchaseOrderHeader> repository, IRequestService requestService, ISupplierService supplierService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IPackageService packageService, IMapper mapper, IReceiptTypeService receiptTypeService,IBranchClassificationService branchClassificationService) : base(repository)
        {
            _branchClassificationService = branchClassificationService;
            _receiptTypeService = receiptTypeService;
            _mapper = mapper;
            _supplierService = supplierService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _itemService = itemService;
            _packageService = packageService;
            _requestService = requestService;
        }

        public IQueryable<RequestPurchaseOrderHeaderListResultVm> GetPurchaseOrderRequestList(string UserId)
        {
            var dataTable = _requestService.Request_GetRequestList(1, UserId);
            var result = (from order in dataTable.ToCollection<RequestPurchaseOrderHeaderListResultVm>().AsQueryable()
                          join supplier in _supplierService.GetAll().AsQueryable() on order.SupplierId equals supplier.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on order.BranchId equals branch.BaseId
                          join branchClass in _branchClassificationService.GetAll().AsQueryable() on branch.BranchClassificationId equals branchClass.BaseId
                          join shipmentType in _shipmentTypeService.GetAll().AsQueryable() on order.ShipmentTypeId equals shipmentType.BaseId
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
                              StepName = order.StepName,
                              StatusName = order.StatusName,
                              NetValue = order.NetValue,
                              TotalAddedDiscount = order.TotalAddedDiscount,
                              TotalDiscount = order.TotalDiscount,
                              BranchClassificationId = branchClass.BaseId
                          }).AsQueryable();
            return result;
        }

        public PurchaseOrderHeaderRequest GetRequestHeader(int id)
        {
            var Heder = (from order in _requestService.Request_GetRequest(id, 1).ToCollection<PurchaseOrderHeaderRequest>().ToList()
                         join supplier in _supplierService.GetAll().AsQueryable() on order.SupplierId equals supplier.BaseId
                         select new PurchaseOrderHeaderRequest
                         {
                             BranchId = order.BranchId,
                             BranchStockId = order.BranchStockId ?? 0,
                             ShipmentTypeId = order.ShipmentTypeId,
                             Closed = order.Closed,
                             CreditPayment = order.CreditPayment,
                             CustomerId = order.CustomerId,
                             DeliveryDate = order.DeliveryDate,
                             DocDate = order.DocDate,
                             DueDate = order.DueDate,
                             EntryDate = order.EntryDate,
                             InvoiceId = order.InvoiceId,
                             NetAfterTax = order.NetAfterTax,
                             Reference = order.Reference,
                             PaymentPeriodDays = order.PaymentPeriodDays,
                             RemarksArab = order.RemarksArab,
                             RemarksEng = order.RemarksEng,
                             StatusId = order.StatusId,
                             SupplierId = order.SupplierId,
                             TotalValue = order.TotalValue,
                             VatPercent = order.VatPercent,
                             supplierName = supplier.Name_Arab,
                             VatValue = order.VatValue,
                             SupplierDelegate = order.SupplierDelegate
                         }).FirstOrDefault();
            return Heder;
        }

        public PurchaseOrderHeaderRequest GetPurchaseOrderHeader(int id)
        {
            var header = (
                from order in _repository.GetAll().AsQueryable()
                join supplier in _supplierService.GetAll().AsQueryable() on order.SupplierId equals supplier.BaseId
                where order.BaseId == id
                select new PurchaseOrderHeaderRequest
                {
                    BranchId = order.BranchId,
                    BranchStockId = order.BranchStockId ?? 0,
                    ShipmentTypeId = order.ShipmentTypeId,
                    Closed = order.Closed,
                    CreditPayment = order.CreditPayment,
                    CustomerId = order.CustomerId,
                    DeliveryDate = order.DeliveryDate,
                    DocDate = order.DocDate,
                    DueDate = order.DueDate,
                    EntryDate = order.EntryDate,
                    InvoiceId = order.InvoiceId,
                    Reference = order.Reference,
                    PaymentPeriodDays = order.PaymentPeriodDays,
                    RemarksArab = order.RemarksArab,
                    RemarksEng = order.RemarksEng,
                    StatusId = order.StatusId,
                    SupplierId = order.SupplierId,
                    TotalValue = order.TotalValue,
                    VatPercent = order.VatPercent,
                    supplierName = supplier.Name_Arab,
                    VatValue = order.VatValue,
                }).FirstOrDefault();
            return header;
        }

        public IQueryable<PurchaseOrderHeaderDto> GetPurchaseOrderDetail()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new PurchaseOrderHeaderDto()
            {
                BaseId = x.BaseId,
                ReceiptId = x.ReceiptId,
                ReceiptTypeId = x.ReceiptTypeId,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                BranchStockId = x.BranchStockId,
                DocDate = x.DocDate,
                SupplierId = x.SupplierId,
                EntryDate = x.EntryDate,
                SupplierName = x.Supplier.Name_Arab,
                InvoiceId = x.InvoiceId,
                RemarksEng = x.RemarksEng,
                VatPercent = x.VatPercent,
                RemarksArab = x.RemarksArab,
                StatusId = x.StatusId,
                ShipmentTypeId = x.ShipmentTypeId,
                StatusName = x.Status.NameArab,
                BranchStockName = x.BranchStock.NameArab,
                Closed = x.Closed,
                CreditPayment = x.CreditPayment,
                DeliveryDate = x.DeliveryDate,
                DueDate = x.DueDate,
                Reference = x.Reference,
                PaymentPeriodDays = x.PaymentPeriodDays,
                ShipmentTypeName = x.ShipmentType.NameArab,
                TotalAddedDiscount = x.TotalAddedDiscount,
                TotalPrice = x.TotalPrice,
                TotalDiscount = x.TotalDiscount,
                TotalValue = x.TotalValue,
                VatValue = x.VatValue,
                NetValue = x.NetValue
            }).AsQueryable();

            return data;
        }


        public IQueryable<PurchaseOrderVm> GetAllOrder()
        {
            var mainItems = from po in _repository.GetAll().AsQueryable()
                            join receiptType in _receiptTypeService.GetAll().AsQueryable() on po.ReceiptTypeId equals receiptType.BaseId
                            select new PurchaseOrderVm()
                            {
                                ReceiptId = po.ReceiptId,
                                BaseId = po.BaseId,
                                Reference = po.Reference,
                                SupplierName = po.Supplier.Name_Arab,
                                SupplierId = po.SupplierId,
                                DocDate = po.DocDate,
                                DeliveryDate = po.DeliveryDate,
                                BranchName = po.Branch.Name_Arab,
                                InvoiceId = po.InvoiceId,
                                ShipmentTypeName = po.ShipmentType.NameArab,
                                EntryDate = po.EntryDate,
                                TotalValue = po.TotalValue,
                                BranchId = po.BranchId,
                                BranchStockId = po.BranchStockId,
                                StatusId = po.StatusId,
                                VatValue = po.VatValue,
                                NetValue = po.NetValue,
                                VatPercent = po.VatPercent.GetValueOrDefault(),
                                TotalAddedDiscount = po.TotalAddedDiscount,
                                TotalDiscount = po.TotalDiscount,
                                TotalPrice = po.TotalPrice,
                                RemarksArab = po.RemarksArab,
                                Notes = po.Notes,
                                ReceiptTypeId = po.ReceiptTypeId,
                                ReceiptTypeName = receiptType.NameArab
                            };
            return mainItems;
        }

        public IQueryable<PurchaseOrderVm> GetAllOrderFoSupplierId(int supplierId)
        {
            var data = _repository.GetAll().AsQueryable().Where(x => x.SupplierId == supplierId).Select(x => new PurchaseOrderVm()
            {
                ReceiptId = x.ReceiptId,
                BaseId = x.BaseId,
                Reference = x.Reference,
                SupplierName = x.Supplier.Name_Arab,
                SupplierId = x.SupplierId,
                DocDate = x.DocDate,
                DeliveryDate = x.DeliveryDate,
                BranchName = x.Branch.Name_Arab,
                InvoiceId = x.InvoiceId,
                ShipmentTypeName = x.ShipmentType.NameArab,
                EntryDate = x.EntryDate,
                TotalValue = x.TotalValue,
                BranchId = x.BranchId,
                BranchStockId = x.BranchStockId,
                StatusId = x.StatusId,
                RemarksArab = x.RemarksArab
            }).AsQueryable();
            return data;
        }

        public List<PurchaseOrderVm> GetAllOrderForIndex()
        {
            throw new NotImplementedException();
        }

        public void AddNewHeader(PurchaseOrderVm orderHeaderVm, string userName, string ipAddress)
        {
            var headerMap = _mapper.Map<PurchaseOrderVm, PurchaseOrderHeader>(orderHeaderVm);

            if (headerMap.BaseId == 0)
            {
                // For Create
                headerMap.BaseId = _repository.GetMaxId();
                orderHeaderVm.BaseIdForHeader = headerMap.BaseId;
                headerMap.Reference = orderHeaderVm.Reference;
                headerMap.BranchId = orderHeaderVm.BranchId;
                headerMap.CreditPayment = orderHeaderVm.CreditPayment;
                headerMap.CustomerId = orderHeaderVm.CustomerId;
                headerMap.DeliveryDate = orderHeaderVm.DeliveryDate;
                headerMap.DueDate = orderHeaderVm.DueDate;
                headerMap.EntryDate = orderHeaderVm.EntryDate;
                headerMap.DocDate = orderHeaderVm.DocDate;
                headerMap.NetValue = orderHeaderVm.NetValue;
                headerMap.TotalValue = orderHeaderVm.TotalValue;
                headerMap.PaymentPeriodDays = orderHeaderVm.PaymentPeriodDays;
                headerMap.ShipmentTypeId = orderHeaderVm.ShipmentTypeId;
                headerMap.StatusId = 1;
                headerMap.SupplierId = (int)orderHeaderVm.SupplierId;
                headerMap.VatValue = orderHeaderVm.VatValue;
                headerMap.ActionType = "I";
                headerMap.ActionDate = DateTime.Now;
                headerMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                headerMap.Hide = false;
                _repository.Insert(headerMap);
                _repository.SaveChanges();
            }
            else
            {
                // For Update
                var oldHeader = _repository.FindBy(x => x.BaseId == headerMap.BaseId).AsNoTracking().FirstOrDefault();
                if (oldHeader != null)
                {
                    headerMap.Reference = oldHeader.Reference;
                    headerMap.BranchId = oldHeader.BranchId;
                    headerMap.CreditPayment = oldHeader.CreditPayment;
                    headerMap.CustomerId = oldHeader.CustomerId;
                    headerMap.DeliveryDate = oldHeader.DeliveryDate;
                    headerMap.DueDate = oldHeader.DueDate;
                    headerMap.EntryDate = oldHeader.EntryDate;
                    headerMap.DocDate = oldHeader.DocDate;
                    headerMap.NetValue = oldHeader.NetValue;
                    headerMap.TotalValue = oldHeader.TotalValue;
                    headerMap.PaymentPeriodDays = oldHeader.PaymentPeriodDays;
                    headerMap.ShipmentTypeId = oldHeader.ShipmentTypeId;
                    headerMap.StatusId = oldHeader.StatusId;
                    headerMap.SupplierId = oldHeader.SupplierId;
                    headerMap.VatValue = oldHeader.VatValue;
                    oldHeader.ActionType = "U";
                    oldHeader.ActionDate = DateTime.Now;
                    headerMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(headerMap);
                    _repository.SaveChanges();
                }
            }
        }


    }
}
