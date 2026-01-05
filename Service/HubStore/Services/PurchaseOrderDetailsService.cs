using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;
using Service.HubStore.Helpers;

namespace Service.MedicalStore.Services
{
    public class PurchaseOrderDetailsService : BaseService<PurchaseOrderDetail>, IPurchaseOrderDetailsService
    {
        private readonly IMapper _mapper;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly ISupplierItemPriceService _supplierItemPriceService;
        private readonly ITradeTypeService _tradeTypeService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IMedicineFormService _medicineFormService;
        private readonly IScientificGroupService _scientificGroupService;
        private readonly IActiveIngredientService _activeIngredientService;
        private readonly IBranchService _branchService;
        private readonly ISupplierService _supplierService;
        private readonly ISectionTypeService _sectionTypeService;
        private readonly IRequestService _requestService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IItemPackageService _itemPackageService;

        public PurchaseOrderDetailsService(IRepository<PurchaseOrderDetail> repository, IRequestService requestService, IItemService itemService, IPackageService packageService, IMapper mapper, IPurchaseOrderHeaderService purchaseOrderHeaderService, ISupplierItemPriceService supplierItemPriceService, ITradeTypeService tradeTypeService, ISectionService sectionService, IMainItemService mainItemService, ISubItemService subItemService, IMedicineFormService medicineFormService, IScientificGroupService scientificGroupService, IActiveIngredientService activeIngredientService , IBranchService branchService , ISupplierService supplierService , ISectionTypeService sectionTypeService , IItemPackageService itemPackageService ) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _mapper = mapper;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _supplierItemPriceService = supplierItemPriceService;
            _tradeTypeService = tradeTypeService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _medicineFormService = medicineFormService;
            _scientificGroupService = scientificGroupService;
            _activeIngredientService = activeIngredientService;
            _branchService = branchService;
            _supplierService = supplierService;
            _sectionTypeService = sectionTypeService;
            _requestService = requestService;
            _itemService = itemService;
            _packageService = packageService;
        }

        public List<PurchaseOrderDetailRequest> GetRequestDetails(int id)
        {
            var details = _requestService.Request_GetRequest(id, 2).ToCollection<PurchaseOrderDetailRequest>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (
                           from order in details
                           from item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId) && x.BaseId == order.ItemId)
                           from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x=>x.BaseId == order.ItemPackageId).DefaultIfEmpty()
                           from package in _packageService.GetAll().AsQueryable().Where(x=>x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                           select new PurchaseOrderDetailRequest
                           {
                               AddedDiscountPercent = order.AddedDiscountPercent,
                               ItemId = order.ItemId,
                               ItemPackageId = order.ItemPackageId,
                               AddedDiscountValue = order.AddedDiscountValue,
                               BonusQuantity = order.BonusQuantity,
                               InQuantity = order.InQuantity,
                               InQuantityBonus = order.InQuantityBonus,
                               MainDiscountPercent = order.MainDiscountPercent,
                               MainDiscountValue = order.MainDiscountValue,
                               NetValue = order.NetValue,
                               Price = order.Price,
                               Quantity = order.Quantity,
                               RemarksArab = order.RemarksArab,
                               RemarksEng = order.RemarksEng,
                               Serial = order.Serial,
                               TotalValue = order.TotalValue,
                               VatValue = order.VatValue,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package != null ? package.NameArab : "",
                               ValueAfterDeduction = order.NetValue.GetValueOrDefault(),
                               ValueAfterTaxes = order.TotalValue - order.MainDiscountValue.GetValueOrDefault() - order.AddedDiscountValue.GetValueOrDefault() - order.VatValue.GetValueOrDefault(),
                               TotalPrice = order.TotalPrice


                           }).ToList();
            return Details;
        }

        public List<PurchaseOrderDetailRequest> GetPurchaseOrderDetails(int id)
        {

            var Details = (from order in _repository.GetAll().AsQueryable()
                           join item in _itemService.GetAll().AsQueryable() on order.ItemId equals item.BaseId
                           join itemPackage in _itemPackageService.GetAll().AsQueryable() on order.ItemPackageId equals itemPackage.BaseId
                           join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                           where order.PurchaseOrderId == id
                           select new PurchaseOrderDetailRequest
                           {
                               AddedDiscountPercent = order.AddedDiscountPercent,
                               ItemId = order.ItemId,
                               ItemPackageId = order.ItemPackageId,
                               AddedDiscountValue = order.AddedDiscountValue,
                               BonusQuantity = order.BonusQuantity,
                               InQuantity = order.InQuantity,
                               InQuantityBonus = order.InQuantityBonus,
                               MainDiscountPercent = order.MainDiscountPercent,
                               MainDiscountValue = order.MainDiscountValue,
                               NetValue = order.NetValue,
                               Price = order.Price,
                               Quantity = order.Quantity,
                               RemarksArab = order.RemarksArab,
                               RemarksEng = order.RemarksEng,
                               Serial = order.Serial,
                               TotalValue = order.TotalValue,
                               VatValue = order.VatValue,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab,
                               ValueAfterDeduction = order.NetValue.GetValueOrDefault(),
                               ValueAfterTaxes = order.TotalValue - order.MainDiscountValue.GetValueOrDefault() - order.AddedDiscountValue.GetValueOrDefault() - order.VatValue.GetValueOrDefault(),
                               TotalPrice = order.TotalPrice
                           }).ToList();
            return Details;
        }



        public void AddNewDetail(PurchaseOrderVm purchaseOrderVm, string userName, string ipAddress)
        {
            var detailMap = _mapper.Map<PurchaseOrderVm, PurchaseOrderDetail>(purchaseOrderVm);

            if (detailMap.BaseId == 0)
            {
                // For Create
                detailMap.BaseId = _repository.GetMaxId();
                detailMap.ItemId = purchaseOrderVm.PurchaseOrderDetail.ItemId;
                detailMap.ItemPackageId = purchaseOrderVm.PurchaseOrderDetail.ItemPackageId;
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
                    detailMap.ItemPackageId = oldDetail.ItemPackageId;
                    detailMap.Price = oldDetail.Price;
                    detailMap.Quantity = oldDetail.Quantity;
                    detailMap.PurchaseOrderId = purchaseOrderVm.BaseId;
                    detailMap.TotalValue = oldDetail.TotalValue;
                    oldDetail.ActionType = "U";
                    oldDetail.ActionDate = DateTime.Now;
                    detailMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(detailMap);
                    _repository.SaveChanges();
                }
            }
        }

        public SuccessMessageDto AddNewOrder(PurchaseOrderVm purchaseOrderVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            if (purchaseOrderVm.BaseId == 0)
            {
                // For Create
                var newHeaderId = _purchaseOrderHeaderService.GetMaxId();

                var orderHeader = new PurchaseOrderHeader()
                {
                    BaseId = newHeaderId,
                    Reference = purchaseOrderVm.Reference,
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
                    NetValue = purchaseOrderVm.NetValue,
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

                var orderDetail = new PurchaseOrderDetail();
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
                    orderDetail.ItemPackageId = item.ItemPackageId;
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
                var detail = new PurchaseOrderDetail();
                if (oldHeader != null)
                {
                    oldHeader.Reference = purchaseOrderVm.Reference;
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
                    oldHeader.NetValue = purchaseOrderVm.NetValue;
                    oldHeader.SupplierId = (int)purchaseOrderVm.SupplierId;
                    oldHeader.ShipmentTypeId = purchaseOrderVm.ShipmentTypeId;
                    oldHeader.Notes = purchaseOrderVm.Notes;
                    oldHeader.VatPercent = purchaseOrderVm.VatPercent;
                    oldHeader.RemarksArab = purchaseOrderVm.RemarksArab;
                    oldHeader.RemarksEng = purchaseOrderVm.RemarksEng;
                    _purchaseOrderHeaderService.Update(oldHeader);

                    var oldDetailDb = _repository.FindBy(x => x.PurchaseOrderId == purchaseOrderVm.BaseId).ToList();
                    if (oldDetailDb != null) _repository.DeleteRange(oldDetailDb);
                    _repository.SaveChanges();

                    var orderDetail = new PurchaseOrderDetail();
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
                        orderDetail.ItemPackageId = item.ItemPackageId;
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



        //Update PurchaseOrder

        public void UpdatePurchaseOrder(PurchaseOrderRequestReaultVM purchaseOrder, string userName, string userId,
            string ipAddress)
        {
            var poHeader = _purchaseOrderHeaderService.GetAll()
                .AsQueryable().FirstOrDefault(x => x.BaseId == purchaseOrder.RequestId);
            if (poHeader != null)
            {
                poHeader.DocDate = purchaseOrder.PurchaseOrderHeaderRequest.DocDate;
                poHeader.EntryDate = DateTime.Now;
                poHeader.SupplierId = purchaseOrder.PurchaseOrderHeaderRequest.SupplierId;
                poHeader.InvoiceId = purchaseOrder.PurchaseOrderHeaderRequest.InvoiceId;
                poHeader.StatusId = purchaseOrder.PurchaseOrderHeaderRequest.StatusId;
                poHeader.TotalValue = purchaseOrder.PurchaseOrderHeaderRequest.TotalValue;
                poHeader.VatValue = purchaseOrder.PurchaseOrderHeaderRequest.VatValue;
                poHeader.CreditPayment = purchaseOrder.PurchaseOrderHeaderRequest.CreditPayment;
                poHeader.DueDate = purchaseOrder.PurchaseOrderHeaderRequest.DueDate;
                poHeader.PaymentPeriodDays = purchaseOrder.PurchaseOrderHeaderRequest.PaymentPeriodDays;
                poHeader.BranchId = purchaseOrder.PurchaseOrderHeaderRequest.BranchId;
                poHeader.ShipmentTypeId = purchaseOrder.PurchaseOrderHeaderRequest.ShipmentTypeId;
                poHeader.DeliveryDate = purchaseOrder.PurchaseOrderHeaderRequest.DeliveryDate;
                poHeader.CustomerId = purchaseOrder.PurchaseOrderHeaderRequest.CustomerId;
                poHeader.Notes = purchaseOrder.PurchaseOrderHeaderRequest.Notes;
                poHeader.DocHeaderId = purchaseOrder.PurchaseOrderHeaderRequest.DocHeaderId;
                poHeader.ActionType = purchaseOrder.PurchaseOrderHeaderRequest.ActionType;
                poHeader.ActionDate = DateTime.Now;
                poHeader.UserDesc = purchaseOrder.PurchaseOrderHeaderRequest.UserDesc;
                poHeader.Hide = purchaseOrder.PurchaseOrderHeaderRequest.Hide;
                poHeader.Closed = purchaseOrder.PurchaseOrderHeaderRequest.Closed;
                poHeader.RemarksArab = purchaseOrder.PurchaseOrderHeaderRequest.RemarksArab;
                poHeader.RemarksEng = purchaseOrder.PurchaseOrderHeaderRequest.RemarksEng;
                poHeader.VatPercent = purchaseOrder.PurchaseOrderHeaderRequest.VatPercent;
                poHeader.BranchStockId = purchaseOrder.PurchaseOrderHeaderRequest.BranchStockId;
                poHeader.Reference = purchaseOrder.PurchaseOrderHeaderRequest.Reference;
                poHeader.NetValue = purchaseOrder.PurchaseOrderHeaderRequest.NetValue;
                poHeader.TotalAddedDiscount = purchaseOrder.PurchaseOrderHeaderRequest.TotalAddedDiscount;
                poHeader.TotalDiscount = purchaseOrder.PurchaseOrderHeaderRequest.TotalDiscount;
                poHeader.TotalPrice = purchaseOrder.PurchaseOrderHeaderRequest.TotalPrice;

                _purchaseOrderHeaderService.Update(poHeader);
            }

            var poDetail = _repository.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrder.RequestId)
                .ToList();
            _repository.DeleteRange(poDetail);

            foreach (var detail in purchaseOrder.PurchaseOrderDetailRequests)
            {
                var detailModel = new PurchaseOrderDetail
                {
                    BaseId = _repository.GetMaxId(),
                    PurchaseOrderId = purchaseOrder.RequestId,
                    Serial = detail.Serial,
                    ItemId = detail.ItemId,
                    Quantity = detail.Quantity,
                    ItemPackageId = detail.ItemPackageId,
                    Price = detail.Price,
                    TotalValue = detail.TotalValue,
                    Notes = detail.Notes,
                    DocHeaderId = detail.DocHeaderId,
                    ActionType = detail.ActionType,
                    ActionDate = DateTime.Now,
                    UserDesc = detail.UserDesc,
                    Hide = detail.Hide,
                    AddedDiscountPercent = Math.Round(detail.AddedDiscountPercent.GetValueOrDefault(), 2),
                    MainDiscountPercent = Math.Round(detail.MainDiscountPercent.GetValueOrDefault(), 2),
                    MainDiscountValue = Math.Round(detail.MainDiscountValue.GetValueOrDefault(), 2),
                    AddedDiscountValue = Math.Round(detail.AddedDiscountValue.GetValueOrDefault(), 2),
                    BonusQuantity = detail.BonusQuantity,
                    InQuantity = detail.InQuantity,
                    RemarksArab = detail.RemarksArab,
                    RemarksEng = detail.RemarksEng,
                    TotalPrice = Math.Round(detail.TotalPrice, 2),
                    VatValue = Math.Round(detail.VatValue.GetValueOrDefault(), 2),
                    NetValue = Math.Round(detail.NetValue.GetValueOrDefault(), 2),
                    InQuantityBonus = detail.InQuantityBonus
                };
                _repository.Insert(detailModel);
                _repository.SaveChanges();
                _itemService.UpdateItemsFromPurchaseOrder(purchaseOrder, userName, userId, ipAddress);
            }
        }

        public IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrderUpdate(int supplierId, DateTime priceDate, DateTime poDocDate, int purchaseOrderId)
        {
            var items = _itemService.GetAll().AsQueryable().Where(x => x.Locked == false);
            var suppliersItems = from sp1 in _supplierItemPriceService.GetAll().AsQueryable()
                                 where
                                   sp1.BaseId ==
                                     (from sp in _supplierItemPriceService.GetAll().AsQueryable()
                                      where
       sp.ItemId == sp1.ItemId &&
       sp.SupplierId == sp1.SupplierId
                                      select new
                                      {
                                          sp.BaseId
                                      }).Max(p => p.BaseId) &&
                                   sp1.SupplierId == supplierId
                                 select new
                                 {
                                     BaseId = sp1.BaseId,
                                     SupplierId = sp1.SupplierId,
                                     ItemId = sp1.ItemId,
                                     MinQuantity = sp1.MinQuantity,
                                     Price = sp1.Price,
                                     StartDate = sp1.StartDate,
                                     EndDate = sp1.EndDate,
                                     Notes = sp1.Notes,
                                     DocHeaderId = sp1.DocHeaderId,
                                     ActionType = sp1.ActionType,
                                     ActionDate = sp1.ActionDate,
                                     UserDesc = sp1.UserDesc,
                                     Hide = sp1.Hide,
                                     AddedDiscount = sp1.AddedDiscount,
                                     MainDiscount = sp1.MainDiscount,
                                     QuantityDiscount = sp1.QuantityDiscount,
                                     SupplierPrice = sp1.SupplierPrice,
                                     VatIncluded = sp1.VatIncluded
                                 };



            var data = (from i in items
                        from supplier in suppliersItems.Where(s => s.ItemId == i.BaseId).DefaultIfEmpty()
                        where
                            i.IsPromoted == false
                        ||
                        ((i.IsPromoted == true

                          &&
                          i.OfferStartDate <= DateTime.Now.Date

                         ) &&
                         i.OfferEndDate >= DateTime.Now.Date

                        )
                        select new ItemPoVm
                        {
                            ItemId = i.BaseId,
                            ItemName = i.NameArab,
                            ItemNameEng = i.NameEng,
                            SectionName = i.Section.SectionName,
                            MainItemName = i.MainItem.MainItemName,
                            SubItemName = i.SubItem.SubItemName,
                            UnitPrice = i.CustomerPrice,
                            VendorName = i.Vendor.NameArab,
                            BuyMainPackageId = i.BuyMainPackage.BaseId,
                            BuyMainPackageName = i.BuyMainPackage.NameArab,
                            BuySubPackageName = i.BuySubPackage.NameArab,
                            BuyTradeTypeName = i.BuyTradeType.NameArab,
                            MedicineFormName = i.MedicineForm.NameArab,
                            ScientificGroupName = i.ScientificGroup.NameArab,
                            SellMainPackageName = i.SellMainPackage.NameArab,
                            SellSubPackageName = i.SellSubPackage.NameArab,
                            SellTradeTypeName = i.SellTradeType.NameArab,
                            Quantity = (
                                        (from PurchaseOrderDetails in _repository.GetAll().AsQueryable()
                                         where
                                     PurchaseOrderDetails.PurchaseOrderId == purchaseOrderId &&
                                     PurchaseOrderDetails.ItemId == i.BaseId
                                         select new
                                         {
                                             PurchaseOrderDetails.Quantity
                                         }).Sum(a => a.Quantity)),
                            BonusQuantity = ((System.Int32?)
                                             (from PurchaseOrderDetails_3 in _repository.GetAll().AsQueryable()
                                              where
                                          PurchaseOrderDetails_3.PurchaseOrderId == purchaseOrderId &&
                                          PurchaseOrderDetails_3.ItemId == i.BaseId
                                              select new
                                              {
                                                  PurchaseOrderDetails_3.BonusQuantity
                                              }).Sum(a => a.BonusQuantity) ?? (System.Int32?)0),
                            AddedDiscount = ((System.Decimal?)
                                             ((from PurchaseOrderDetails_2 in _repository.GetAll().AsQueryable()
                                               where
                                           PurchaseOrderDetails_2.PurchaseOrderId == purchaseOrderId &&
                                           PurchaseOrderDetails_2.ItemId == i.BaseId
                                               select new
                                               {
                                                   PurchaseOrderDetails_2.AddedDiscountPercent
                                               }).First().AddedDiscountPercent) ?? (System.Decimal?)((System.Decimal?)
                                                                                                        ((from s in
                                                                                                                    _supplierItemPriceService
                                                                                                                        .GetAll()
                                                                                                                        .AsQueryable()
                                                                                                          where
                                                                                                      s.BaseId ==
                                                                                                      (from s0 in
                                                                                                              _supplierItemPriceService
                                                                                                                  .GetAll()
                                                                                                                  .AsQueryable()
                                                                                                       where
                                                                                                   s0
                                                                                                       .ItemId ==
                                                                                                   s.ItemId &&
                                                                                                   s0
                                                                                                       .SupplierId ==
                                                                                                   s.SupplierId
                                                                                                       select
                                                                                                   new
                                                                                                   {
                                                                                                       s0
                                                                                                           .BaseId
                                                                                                   })
                                                                                                      .Max(p =>
                                                                                                          p.BaseId) &&
                                                                                                      (from s0 in
                                                                                                              _supplierItemPriceService
                                                                                                                  .GetAll()
                                                                                                                  .AsQueryable()
                                                                                                       where
                                                                                                   s0
                                                                                                       .ItemId ==
                                                                                                   s.ItemId &&
                                                                                                   s0
                                                                                                       .SupplierId ==
                                                                                                   s.SupplierId
                                                                                                       select
                                                                                                   new
                                                                                                   {
                                                                                                       s0
                                                                                                           .BaseId
                                                                                                   })
                                                                                                      .Max(p =>
                                                                                                          p.BaseId) !=
                                                                                                      null &&
                                                                                                      s.SupplierId ==
                                                                                                      supplierId &&
                                                                                                      supplierId !=
                                                                                                      null &&
                                                                                                      s.EndDate ==
                                                                                                      null &&
                                                                                                      s.ItemId ==
                                                                                                      i
                                                                                                          .BaseId &&
                                                                                                      s.AddedDiscount !=
                                                                                                      null
                                                                                                          orderby
                                                                                                      s.BaseId
                                                                                                          descending
                                                                                                          select new
                                                                                                          {
                                                                                                              s.AddedDiscount
                                                                                                          }).Take(1)
                                                                                                            .First()
                                                                                                            .AddedDiscount) ??
                                                                                                        (System.Decimal?)0)),
                            AddedDiscountValue = 0,
                            MainDiscount = ((System.Decimal?)
                                            ((from PurchaseOrderDetails_1 in _repository.GetAll().AsQueryable()
                                              where
                                          PurchaseOrderDetails_1.PurchaseOrderId == purchaseOrderId &&
                                          PurchaseOrderDetails_1.ItemId == i.BaseId
                                              select new
                                              {
                                                  PurchaseOrderDetails_1.MainDiscountPercent
                                              }).First().MainDiscountPercent) ?? (System.Decimal?)((System.Decimal?)
                                                                                                      ((from s1 in
                                                                                                                  _supplierItemPriceService
                                                                                                                      .GetAll()
                                                                                                                      .AsQueryable()
                                                                                                        where
                                                                                                    s1.BaseId ==
                                                                                                    (from s2 in
                                                                                                            _supplierItemPriceService
                                                                                                                .GetAll()
                                                                                                                .AsQueryable()
                                                                                                     where
                                                                                                 s2
                                                                                                     .ItemId ==
                                                                                                 s1
                                                                                                     .ItemId &&
                                                                                                 s2
                                                                                                     .SupplierId ==
                                                                                                 s1
                                                                                                     .SupplierId
                                                                                                     select new
                                                                                                     {
                                                                                                         s2
                                                                                                     .BaseId
                                                                                                     }).Max(
                                                                                                        p => p
                                                                                                            .BaseId) &&
                                                                                                    (from s2 in
                                                                                                            _supplierItemPriceService
                                                                                                                .GetAll()
                                                                                                                .AsQueryable()
                                                                                                     where
                                                                                                 s2
                                                                                                     .ItemId ==
                                                                                                 s1
                                                                                                     .ItemId &&
                                                                                                 s2
                                                                                                     .SupplierId ==
                                                                                                 s1
                                                                                                     .SupplierId
                                                                                                     select new
                                                                                                     {
                                                                                                         s2
                                                                                                     .BaseId
                                                                                                     }).Max(
                                                                                                        p => p
                                                                                                            .BaseId) !=
                                                                                                    null &&
                                                                                                    s1
                                                                                                        .SupplierId ==
                                                                                                    supplierId &&
                                                                                                    s1.EndDate ==
                                                                                                    null &&
                                                                                                    s1.ItemId ==
                                                                                                    i.BaseId &&
                                                                                                    s1
                                                                                                        .MainDiscount !=
                                                                                                    null
                                                                                                        orderby
                                                                                                    s1.BaseId
                                                                                                        descending
                                                                                                        select new
                                                                                                        {
                                                                                                            s1
                                                                                                        .MainDiscount
                                                                                                        }).Take(1).First()
                                                                                                          .MainDiscount) ??
                                                                                                      (System.Decimal?)(
                                                                                                          (System.Decimal?)
                                                                                                          ((from Items in
                                                                                                                      _itemService
                                                                                                                          .GetAll()
                                                                                                                          .AsQueryable()
                                                                                                            where
                                                                                                        Items
                                                                                                            .BaseId ==
                                                                                                        i.BaseId
                                                                                                            select new
                                                                                                            {
                                                                                                                Items
                                                                                                            .MainDiscount
                                                                                                            }).First()
                                                                                                              .MainDiscount) ??
                                                                                                          (System.Decimal?)0))
                                ),
                            SupplierId = supplier.SupplierId,
                            MinQuantity = supplier.MinQuantity,
                            NoVAT = i.NoVat,
                            CustomerPrice =
                                    ((from PurchaseOrderDetails in _repository.GetAll().AsQueryable()
                                      where
                                          PurchaseOrderDetails.PurchaseOrderId == purchaseOrderId &&
                                          PurchaseOrderDetails.ItemId == i.BaseId
                                      select new
                                      {
                                          Price = PurchaseOrderDetails.Price
                                      }).First().Price == 0 ? supplier.Price : i.CustomerPrice.GetValueOrDefault()).Value,
                            IsPromoted = i.IsPromoted,
                            OfferStartDate = i.OfferStartDate,
                            OfferEndDate = i.OfferEndDate,
                            OfferEndedDate = i.OfferEndedDate,
                            BonusQuantitySum = (int?)
                                (from PurchaseOrderDetails_3 in _repository.GetAll().AsQueryable()
                                 where
                             PurchaseOrderDetails_3.PurchaseOrderId == purchaseOrderId &&
                             PurchaseOrderDetails_3.ItemId == i.BaseId
                                 select new
                                 {
                                     PurchaseOrderDetails_3.BonusQuantity
                                 }).Sum(a => a.BonusQuantity)
                        });

            return data;
        }




        public IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrder(int supplierId, DateTime priceDate, DateTime PoDocDate)
        {

            var items = _itemService.GetAll().AsQueryable().Where(x => x.Locked == false);
            var suppliersItems = from sp1 in _supplierItemPriceService.GetAll().AsQueryable()
                                 where
                                   sp1.BaseId ==
                                     (from sp in _supplierItemPriceService.GetAll().AsQueryable()
                                      where
       sp.ItemId == sp1.ItemId &&
       sp.SupplierId == sp1.SupplierId
                                      select new
                                      {
                                          sp.BaseId
                                      }).Max(p => p.BaseId) &&
                                   sp1.SupplierId == supplierId
                                 select new
                                 {
                                     BaseId = sp1.BaseId,
                                     SupplierId = sp1.SupplierId,
                                     ItemId = sp1.ItemId,
                                     MinQuantity = sp1.MinQuantity,
                                     Price = sp1.Price,
                                     StartDate = sp1.StartDate,
                                     EndDate = sp1.EndDate,
                                     Notes = sp1.Notes,
                                     DocHeaderId = sp1.DocHeaderId,
                                     ActionType = sp1.ActionType,
                                     ActionDate = sp1.ActionDate,
                                     UserDesc = sp1.UserDesc,
                                     Hide = sp1.Hide,
                                     AddedDiscount = sp1.AddedDiscount,
                                     MainDiscount = sp1.MainDiscount,
                                     QuantityDiscount = sp1.QuantityDiscount,
                                     SupplierPrice = sp1.SupplierPrice,
                                     VatIncluded = sp1.VatIncluded
                                 };


            var data = (from item in items
                        from supplier in suppliersItems.Where(s => s.ItemId == item.BaseId).DefaultIfEmpty()
                        select new ItemPoVm()
                        {
                            ItemId = item.BaseId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            SectionName = item.Section.SectionName,
                            MainItemName = item.MainItem.MainItemName,
                            SubItemName = item.SubItem.SubItemName,
                            UnitPrice = item.CustomerPrice,
                            VendorName = item.Vendor.NameArab,
                            // ActiveIngredientName = item.ActiveIngredient.ActiveIngredientName,
                            BuyMainPackageId = item.BuyMainPackage.BaseId,
                            BuyMainPackageName = item.BuyMainPackage.NameArab,
                            BuySubPackageName = item.BuySubPackage.NameArab,
                            BuyTradeTypeName = item.BuyTradeType.NameArab,
                            MedicineFormName = item.MedicineForm.NameArab,
                            ScientificGroupName = item.ScientificGroup.NameArab,
                            SellMainPackageName = item.SellMainPackage.NameArab,
                            SellSubPackageName = item.SellSubPackage.NameArab,
                            SellTradeTypeName = item.SellTradeType.NameArab,
                            Quantity = 0,
                            AddedDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.AddedDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.AddedDiscount).FirstOrDefault() ?? 0,
                            AddedDiscountValue = 0,
                            MainDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.MainDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.MainDiscount).FirstOrDefault() ?? 0,
                            MainDiscountValue = 0,
                            ItemValue = 0,
                            ValueAfterDeduction = 0,
                            ValueAfterTaxes = 0,
                            TaxesValue = 0,
                            BonusQuantity = 0,
                            SupplierId = supplier.SupplierId,
                            MinQuantity = supplier.MinQuantity,
                            NoVAT = item.NoVat,
                            CustomerPrice = item.CustomerPrice.GetValueOrDefault(),
                            IsPromoted = item.IsPromoted,
                            OfferStartDate = item.OfferStartDate,
                            OfferEndDate = item.OfferEndDate,
                            OfferEndedDate = item.OfferEndedDate,
                            //PreviousStockInQty = purchase.InQuantity.GetValueOrDefault(),
                            IsBatched = item.IsBatched,
                            IsExpired = item.IsExpired
                        });

            data = data.Where(x => (x.IsPromoted == false) || (x.IsPromoted == true && x.OfferStartDate <= PoDocDate && x.OfferEndDate >= PoDocDate));

            return data;

        }

        public IQueryable<ChangeInPriceDto> GetChangeInPrices(DateTime fromDate, DateTime toDate, decimal? percent)
        {
            var res = from poDetail in _repository.GetAll().AsQueryable()
                from item in _itemService.GetAll().AsQueryable().Where(x=>x.BaseId == poDetail.ItemId)
                from section in _sectionService.GetAll().AsQueryable().Where(x=>x.BaseId == item.SectionId)
                from sectionType in _sectionTypeService.GetAll().AsQueryable().Where(x => x.BaseId == section.SectionTypeId)
                      from mainItem in _mainItemService.GetAll().AsQueryable().Where(x=>x.BaseId == item.MainItemId)
            from subItem in _subItemService.GetAll().AsQueryable().Where(x=>x.BaseId == item.SubItemId)
                      group new { poDetail, item , section , sectionType, mainItem , subItem } by new { poDetail.ItemId, poDetail.PurchaseOrderId, poDetail.BaseId , poDetail.TotalPrice , poDetail.Quantity, ItemName = item.NameArab , ItemNameEng = item.NameEng, section.SectionName , subItem.SubItemName , mainItem.MainItemName , SectionTypeName = sectionType.NameArab}
                into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    BaseId = g.Key.BaseId,
                    PurchaseOrderId = g.Key.PurchaseOrderId,
                    Price = g.Key.TotalPrice / g.Key.Quantity,
                    ItemName = g.Key.ItemName,
                    ItemNameEng = g.Key.ItemNameEng,
                    SectionName = g.Key.SectionName,
                    SubItemName = g.Key.SubItemName,
                    MainItemName = g.Key.MainItemName,
                    SectionTypeName = g.Key.SectionTypeName
                };

            var data =
                (from header in _purchaseOrderHeaderService.GetAll().AsQueryable()
                        .Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
            from supplier in _supplierService.GetAll().AsQueryable().Where(x=>x.BaseId == header.SupplierId)
                 from last in res.Where(x => x.PurchaseOrderId == header.BaseId).AsQueryable().OrderByDescending(p => p.BaseId).Take(1).DefaultIfEmpty()
                 from previousLast in res.Where(x => x.PurchaseOrderId == header.BaseId).AsQueryable().OrderByDescending(p => p.BaseId).Skip(1).Take(1).DefaultIfEmpty()
                 select new ChangeInPriceDto()
                 {
                     ItemId = last.ItemId,
                     LastPrice = last.Price,
                     PreviousLastPrice = previousLast.Price,
                     SubItemName = last.SubItemName,
                     SectionName = last.SectionName,
                     SectionTypeName = last.SectionTypeName,
                     MainItemName = last.MainItemName,
                     SupplierName = supplier.Name_Arab,
                     ItemName = last.ItemName,
                     ItemNameEng = last.ItemNameEng,
                     ChangeInPrice = last.Price - previousLast.Price,
                     ChangeInPricePercent = ((last.Price - previousLast.Price) / previousLast.Price) * 100
                 }).Distinct();
            return percent != null ? data.Where(x => Math.Abs(x.ChangeInPricePercent)  >= percent) : data.Where(x=>x.ChangeInPrice > 0 || x.ChangeInPrice <0);
        }
    }
}
