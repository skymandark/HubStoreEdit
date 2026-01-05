using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class DirectInvoicesAndStockInVm
    {
        public int RequestId { get; set; }

        // For PurchaseOrder
        public PurchaseOrderHeaderRequestReault PurchaseOrderHeaderRequest { get; set; }
        public List<PurchaseOrderDetailRequestReault> PurchaseOrderDetailRequests { get; set; }

        // For StockIn
        public StockInRequestVm stockInRequestVm { get; set; }
        public List<StockInDetailsRequestVm> StockInDetailsRequestVm { get; set; }

        // For SupplierInvoice
        public InvoiceVm invoiceVm { get; set; }
        public List<SupplierInvoiceDetailDto> PoInvoices { get; set; }

    }

    public class DirectPoItemsVm
    {
        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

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

        [Display(Name = "الشكل")]
        public string MedicineFormName { get; set; }

        [Display(Name = "وحده بيع")]
        public string SellMainPackageName { get; set; }

        [Display(Name = "محتوي وحده البيع")]
        public string SellSubPackageName { get; set; }

        public int BuyMainPackageId { get; set; }

        public decimal CustomerPrice { get; set; }

        public decimal EditedTotalPrice { get; set; }
        public string BuyMainPackageName { get; set; }
        public string BuySubPackageName { get; set; }
        public decimal? UnitPrice { get; set; }
        public string BuyTradeTypeName { get; set; }
        public string SellTradeTypeName { get; set; }
        public string ScientificGroupName { get; set; }
        public string Notes { get; set; }

        public bool IsBatched { get; set; }
        public bool IsExpired { get; set; }

        public decimal Quantity { get; set; }
        public decimal? AddedDiscount { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MainDiscount { get; set; }

        public decimal? MainDiscountValue { get; set; }
        public decimal? ItemValue { get; set; }
        public int? BonusQuantity { get; set; }
        public int? MinQuantity { get; set; }
        public bool? NoVAT { get; set; }

        public int? QuotaQuantity { get; set; }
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

        [Display(Name = "العرض ينتهى فى ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }


        public string BatchNumber { get; set; }

    }


    public class DirectTempDataVm
    {

        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public int PackageId { get; set; }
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
        public decimal ValueAfterTaxes { get; set; }
        public decimal ValueAfterDeduction { get; set; }
        public decimal TotalPrice { get; set; }

        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        //Temp
        public int TempOrder { get; set; }

    }
}