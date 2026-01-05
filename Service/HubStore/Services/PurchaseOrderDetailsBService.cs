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

namespace Service.HubStore.Services
{
    public class PurchaseOrderDetailsBService : BaseService<PurchaseOrderDetailB>, IPurchaseOrderDetailsBService
    {
        private readonly IMapper _mapper;
        private readonly IPurchaseOrderHeaderBService _purchaseOrderHeaderService;
        public PurchaseOrderDetailsBService(IRepository<PurchaseOrderDetailB> repository, IMapper mapper, IPurchaseOrderHeaderBService purchaseOrderHeaderService) : base(repository)
        {
            _mapper = mapper;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
        }

        public void AddNewDetail(PurchaseOrderBVm purchaseOrderVm, string userName, string ipAddress)
        {
            var detailMap = _mapper.Map<PurchaseOrderBVm, PurchaseOrderDetailB>(purchaseOrderVm);

            if (detailMap.BaseId == 0)
            {
                // For Create
                detailMap.BaseId = _repository.GetMaxId();
                detailMap.ItemId = purchaseOrderVm.PurchaseOrderDetail.ItemId;
                detailMap.PackageId = purchaseOrderVm.PurchaseOrderDetail.PackageId;
                detailMap.Price = purchaseOrderVm.PurchaseOrderDetail.Price;
                detailMap.Quantity = purchaseOrderVm.PurchaseOrderDetail.Quantity;
                detailMap.PurchaseOrderId = purchaseOrderVm.BaseIdForHeader;
                detailMap.TotalValue = purchaseOrderVm.PurchaseOrderDetail.TotalValue;
                detailMap.ActionType = "I";
                detailMap.ActionDate = DateTime.Now;
                detailMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                detailMap.Hide = false;
                _repository.Insert(detailMap);
                _repository.SaveChanges();
            }
            else
            {
                // For Update
                var oldDetail = _repository.FindBy(x => x.BaseId == detailMap.BaseId).AsNoTracking().FirstOrDefault();
                if (oldDetail != null)
                {
                    detailMap.ItemId = oldDetail.ItemId;
                    detailMap.PackageId = oldDetail.PackageId;
                    detailMap.Price = oldDetail.Price;
                    detailMap.Quantity = oldDetail.Quantity;
                    detailMap.PurchaseOrderId = purchaseOrderVm.OrderNo;
                    detailMap.TotalValue = oldDetail.TotalValue;
                    oldDetail.ActionType = "U";
                    oldDetail.ActionDate = DateTime.Now;
                    detailMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(detailMap);
                    _repository.SaveChanges();
                }
            }
        }

        public SuccessMessageDto AddNewOrder(PurchaseOrderBVm purchaseOrderVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            if (purchaseOrderVm.BaseId == 0)
            {
                // For Create
                var newHeaderId = _purchaseOrderHeaderService.GetMaxId();

                var orderHeader = new PurchaseOrderHeaderB()
                {
                    BaseId = newHeaderId,
                    OrderNo = purchaseOrderVm.OrderNo,
                    BranchId = purchaseOrderVm.BranchId,
                    BranchStockId = purchaseOrderVm.BranchStockId,
                    DueDate = purchaseOrderVm.DueDate,
                    CreditPayment = purchaseOrderVm.CreditPayment,
                    EntryDate = DateTime.Today.Date,
                    DeliveryDate = purchaseOrderVm.DeliveryDate,
                    TotalValue = purchaseOrderVm.TotalValue,
                    ShipmentTypeId = purchaseOrderVm.ShipmentTypeId,
                    StatusId = 1,
                    DocDate = purchaseOrderVm.DocDate,
                    VatValue = purchaseOrderVm.VatValue,
                    VatPercent = purchaseOrderVm.VatPercent,
                    NetAfterTax = purchaseOrderVm.NetAfterTax,
                    RemarksArab = purchaseOrderVm.RemarksArab,
                    RemarksEng = purchaseOrderVm.RemarksEng,
                    Closed = false,
                    SupplierId = (int)purchaseOrderVm.SupplierId,
                    PaymentPeriodDays = purchaseOrderVm.PaymentPeriodDays,
                    Notes = purchaseOrderVm.Notes,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                    Hide = false,
                    ActionDate = DateTime.Now,
                    ActionType = "I"
                };

                _purchaseOrderHeaderService.Insert(orderHeader);

                var orderDetail = new PurchaseOrderDetailB();
                var serial = 1;
                foreach (var item in purchaseOrderVm.PurchaseOrderDetailList)
                {
                    orderDetail.BaseId = _repository.GetMaxId();
                    orderDetail.PurchaseOrderId = newHeaderId;
                    orderDetail.Serial = serial;
                    //orderDetail.BranchId = item.BranchId;
                    orderDetail.Price = item.Price;
                    orderDetail.Quantity = item.Quantity;
                    orderDetail.NetValue = item.NetValue;
                    orderDetail.VatValue = item.VatValue;
                    orderDetail.TotalValue = item.TotalValue;
                    orderDetail.ItemId = item.ItemId;
                    orderDetail.PackageId = item.PackageId;
                    orderDetail.MainDiscountPercent = item.MainDiscountPercent;
                    orderDetail.MainDiscountValue = item.MainDiscountValue;
                    orderDetail.AddedDiscountPercent = item.AddedDiscountPercent;
                    orderDetail.AddedDiscountValue = item.AddedDiscountValue;
                    orderDetail.BonusQuantity = item.BonusQuantity;
                    orderDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    orderDetail.Hide = false;
                    orderDetail.ActionDate = DateTime.Now;
                    orderDetail.ActionType = "I";
                    orderDetail.Notes = item.Notes;
                    _repository.Insert(orderDetail);
                    _repository.SaveChanges();
                    serial++;
                }

                model.Message = " تم اضافة الفاتورة بنجاح";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldHeader = _purchaseOrderHeaderService.FindBy(x => x.BaseId == purchaseOrderVm.BaseId).AsNoTracking().FirstOrDefault();
                var oldDetail = _repository.FindBy(x => x.PurchaseOrderId == oldHeader.BaseId).AsNoTracking().ToList();
                var detail = new PurchaseOrderDetailB();
                if (oldHeader != null)
                {
                    oldHeader.OrderNo = purchaseOrderVm.OrderNo;
                    oldHeader.BranchId = purchaseOrderVm.BranchId;
                    oldHeader.BranchStockId = purchaseOrderVm.BranchStockId;
                    oldHeader.DueDate = purchaseOrderVm.DueDate;
                    oldHeader.CreditPayment = purchaseOrderVm.CreditPayment;
                    //oldHeader.CustomerId = purchaseOrderVm.CustomerId;

                    oldHeader.EntryDate = DateTime.Now;
                    oldHeader.DeliveryDate = purchaseOrderVm.DeliveryDate;
                    oldHeader.TotalValue = purchaseOrderVm.TotalValue;
                    //oldHeader.StatusId = purchaseOrderVm.StatusId;
                    oldHeader.DocDate = purchaseOrderVm.DocDate;
                    oldHeader.VatValue = purchaseOrderVm.VatValue;
                    oldHeader.NetAfterTax = purchaseOrderVm.NetAfterTax;
                    oldHeader.SupplierId = (int)purchaseOrderVm.SupplierId;
                    oldHeader.ShipmentTypeId = purchaseOrderVm.ShipmentTypeId;
                    oldHeader.Notes = purchaseOrderVm.Notes;
                    oldHeader.VatPercent = purchaseOrderVm.VatPercent;
                    oldHeader.NetAfterTax = purchaseOrderVm.NetAfterTax;
                    oldHeader.RemarksArab = purchaseOrderVm.RemarksArab;
                    oldHeader.RemarksEng = purchaseOrderVm.RemarksEng;
                    _purchaseOrderHeaderService.Update(oldHeader);

                    var oldDetailDb = _repository.FindBy(x => x.PurchaseOrderId == purchaseOrderVm.BaseId).ToList();
                    if (oldDetailDb != null) _repository.DeleteRange(oldDetailDb);
                    _repository.SaveChanges();

                    var orderDetail = new PurchaseOrderDetailB();
                    var serial = 1;
                    foreach (var item in purchaseOrderVm.PurchaseOrderDetailList)
                    {
                        orderDetail.BaseId = _repository.GetMaxId();
                        orderDetail.PurchaseOrderId = purchaseOrderVm.BaseId;
                        orderDetail.Serial = serial;
                        //orderDetail.BranchId = item.BranchId;
                        orderDetail.Price = item.Price;
                        orderDetail.Quantity = item.Quantity;
                        orderDetail.TotalValue = item.TotalValue;
                        orderDetail.NetValue = item.NetValue;
                        orderDetail.VatValue = item.VatValue;
                        orderDetail.ItemId = item.ItemId;
                        orderDetail.PackageId = item.PackageId;
                        orderDetail.Notes = item.Notes;
                        orderDetail.MainDiscountPercent = item.MainDiscountPercent;
                        orderDetail.MainDiscountValue = item.MainDiscountValue;
                        orderDetail.AddedDiscountPercent = item.AddedDiscountPercent;
                        orderDetail.AddedDiscountValue = item.AddedDiscountValue;
                        orderDetail.BonusQuantity = item.BonusQuantity;
                        orderDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        orderDetail.Hide = false;
                        orderDetail.ActionDate = DateTime.Now;
                        orderDetail.ActionType = "I";
                        _repository.Insert(orderDetail);
                        _repository.SaveChanges();
                        serial++;
                    }

                    model.Success = true;
                    model.Message = " تم تعديل الفاتورة بنجاح";
                }
            }
            return model;
        }
    }
}
