using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class PurchaseOrderHeaderBService : BaseService<PurchaseOrderHeaderB>, IPurchaseOrderHeaderBService
    {
        private readonly IMapper _mapper;
        public PurchaseOrderHeaderBService(IRepository<PurchaseOrderHeaderB> repository, IMapper mapper) : base(repository)
        {
            _mapper = mapper;
        }

        public List<PurchaseOrderBVm> GetAllOrder()
        {
            var mainItems = _repository.GetAll().AsQueryable().Select(x => new PurchaseOrderBVm()
            {
                BaseId = x.BaseId,
                OrderNo = x.OrderNo,
                SupplierName = x.Supplier.Name_Arab,
                SupplierId = x.SupplierId,
                DocDate = x.DocDate,
                DeliveryDate = x.DeliveryDate,
                BranchName = x.Branch.Name_Arab,
                InvoiceId = x.InvoiceId,
                ShipmentTypeName = x.ShipmentType.NameArab,
                EntryDate = x.EntryDate,
                BranchId = x.BranchId

            }).ToList();
            return mainItems;
        }

        public List<PurchaseOrderBVm> GetAllOrderForIndex()
        {
            throw new NotImplementedException();
        }

        public void AddNewHeader(PurchaseOrderBVm orderHeaderVm, string userName, string ipAddress)
        {
            var headerMap = _mapper.Map<PurchaseOrderBVm, PurchaseOrderHeaderB>(orderHeaderVm);

            if (headerMap.BaseId == 0)
            {
                // For Create
                headerMap.BaseId = _repository.GetMaxId();
                orderHeaderVm.BaseIdForHeader = headerMap.BaseId;
                headerMap.OrderNo = orderHeaderVm.OrderNo;
                headerMap.BranchId = orderHeaderVm.BranchId;
                headerMap.CreditPayment = orderHeaderVm.CreditPayment;
                headerMap.CustomerId = orderHeaderVm.CustomerId;
                headerMap.DeliveryDate = orderHeaderVm.DeliveryDate;
                headerMap.DueDate = orderHeaderVm.DueDate;
                headerMap.EntryDate = orderHeaderVm.EntryDate;

                headerMap.DocDate = orderHeaderVm.DocDate;
                headerMap.NetAfterTax = orderHeaderVm.NetAfterTax;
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
                    headerMap.OrderNo = oldHeader.OrderNo;
                    headerMap.BranchId = oldHeader.BranchId;
                    headerMap.CreditPayment = oldHeader.CreditPayment;
                    headerMap.CustomerId = oldHeader.CustomerId;
                    headerMap.DeliveryDate = oldHeader.DeliveryDate;
                    headerMap.DueDate = oldHeader.DueDate;
                    headerMap.EntryDate = oldHeader.EntryDate;

                    headerMap.DocDate = oldHeader.DocDate;
                    headerMap.NetAfterTax = oldHeader.NetAfterTax;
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
