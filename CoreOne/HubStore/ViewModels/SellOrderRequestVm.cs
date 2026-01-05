using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SellOrderRequestVm
    {
        public int RequestId { get; set; }
        public int OnLoad { get; set; } = 1;
        public SellOrderHeaderRequestReault SellOrderHeaderRequestReault { get; set; }
        public List<SellOrderDetailRequestReault> SellOrderDetailRequestReault { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<ShipmentType> ShipmentTypeList { get; set; }
        public SellOrderHeaderType SellOrderHeaderType { get; set; }
        public List<SellOrderDetailsType> SellOrderDetailsType { get; set; }

        public List<SellOrderDetailsDto> SellOrderDetailsDto { get; set; }

        public int WithoutCommits { get; set; }
        public int TempOrder { get; set; }
        //For Client
        public string DoctorName { get; set; }
        public string AddressArab { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsRevised { get; set; }
    }
    public class SellOrderDetailsVm
    {


        public int SellOrderId { get; set; }

        [ForeignKey("SellOrderId")]
        public SellOrderHeader SellOrderHeader { get; set; }

        public int? Serial { get; set; }

        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; }

        public int ItemPackageId { get; set; }

        [ForeignKey("PackageId")]
        public Package Package { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }


        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal? MainDiscountPercent { get; set; }

        public decimal? MainDiscountValue { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? AddedDiscountPercent { get; set; }

        public decimal? AddedDiscountValue { get; set; } = 0;

        public int? BonusQuantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? VatValue { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal? NetValue { get; set; }


        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }



        //For SellOrder Master Detail (24/12/2019)
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public string PackageName { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


    }
    public class SellOrderHeaderDto
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetAfterTax { get; set; }
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? ShipmentTypeId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }

    public class SellOrderDetailsDto
    {

        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal Quantity { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }
        public int TempOrder { get; set; }
    }

    public class ClientTargetVm
    {
        public decimal? ClientTarget { get; set; }
        public decimal LastMonthWithdraws { get; set; }
        public decimal CurrentMonthWithdraws { get; set; }
    }

    public class SellOrderRequestReaultVM
    {
        public int RequestId { get; set; }
        public SellOrderHeaderRequestReault PurchaseOrderHeaderRequest { get; set; }
        public List<SellOrderDetailRequestReault> PurchaseOrderDetailRequests { get; set; }
    }

    public class SellOrderHeaderRequestReault
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int ClientId { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }
        public string UserId { get; set; }
        public string Reference { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public string ClientName { get; set; }
        public string ClientDelegate { get; set; }
        public long? InvoiceId { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public int? ShipmentTypeId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DeliveryDate { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public bool IsRevised { get; set; }
        public int? OrdersStatusDefId { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public string ShipmentTypeName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeficient { get; set; }
        public string Username { get; set; }

        public string OrderStatusName { get; set; }
        public decimal? clientTarget { get; set; }
        public decimal PrevWithdraws { get; set; }
        public decimal CurrentWithdraws { get; set; }

    }

    public class SellOrderDetailRequestReault
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public int PackageId { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }

    }

    public class SellOrderHeaderType
    {

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int ClientId { get; set; }
        public string Reference { get; set; }
        public string ClientPurchaseOrderId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int? BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? ShipmentTypeId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? IsRevised { get; set; }
        public int? OrdersStatusDefId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }
        public string ClientDelegate { get; set; }
    }
    public class SellOrderDetailsType
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public int ItemPackageId { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

    }


    public class SellOrderHeaderForStockOutDto
    {
        public int BaseId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public decimal TotalValue { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public int StatusId { get; set; }

    }

    public class ItemSellOrderVm
    {
        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        public int? PackageCount { get; set; }

        [Display(Name = "كود المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "اسم المورد")]
        public string SupplierName { get; set; }

        [Display(Name = "المادة الفعالة")]
        public string ActiveIngredientName { get; set; }


        [Display(Name = "القسم الرئيسى")]
        public string SectionName { get; set; }

        [Display(Name = "القسم الفرعى")]
        public string MainItemName { get; set; }

        [Display(Name = "مجموعة الصنف")]
        public string SubItemName { get; set; }

        [Display(Name = "المُصَنّع")]
        public string VendorName { get; set; }

        public long? StockAccount { get; set; }

        [Display(Name = "الشكل")]
        public string MedicineFormName { get; set; }

        [Display(Name = "وحده بيع")]
        public string SellMainPackageName { get; set; }

        [Display(Name = "محتوي وحده البيع")]
        public string SellSubPackageName { get; set; }

        public int BuyMainPackageId { get; set; }





        [Display(Name = "وحده شراء")]
        public string BuyMainPackageName { get; set; }

        [Display(Name = "محتوي وحده الشراء")]
        public string BuySubPackageName { get; set; }


        [Display(Name = "سعر الوحدة")]
        public decimal? UnitPrice { get; set; }


        public bool Locked { get; set; }


        [Display(Name = "نوع التداول للبيع")]
        public string BuyTradeTypeName { get; set; }


        [Display(Name = "نوع التداول للشراء")]
        public string SellTradeTypeName { get; set; }

        [Display(Name = "المجموعة العلمية")]
        public string ScientificGroupName { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        public int? Quantity { get; set; }
        public decimal? AddedDiscount { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        [Display(Name = "الخصم الأساسي")]
        public decimal? MainDiscount { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? PriceDate { get; set; }

        public decimal? MainDiscountValue { get; set; }
        public decimal? ItemValue { get; set; }
        public decimal? ValueAfterDeduction { get; set; }
        public decimal? ValueAfterTaxes { get; set; }
        public decimal? TaxesValue { get; set; }
        public int? BonusQuantity { get; set; }

        public bool IsDeficient { get; set; }
        public int? QuotaQuantity { get; set; }

        public bool IsAdmin { get; set; }
        public bool? NoVat { get; set; } = false;

        public decimal QuantityOnWay { get; set; }

        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }


        [Display(Name = "تاريخ بداية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferStartDate { get; set; }


        [Display(Name = "تاريخ نهاية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndDate { get; set; }


        [Display(Name = "العرض ينتهى فى ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndedDate { get; set; }

        public decimal ConsumerPrice { get; set; }


    }
}
