using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemPoVm
    {
        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }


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


        [Display(Name = "وحده شراء")]
        public string BuyMainPackageName { get; set; }

        [Display(Name = "محتوي وحده الشراء")]
        public string BuySubPackageName { get; set; }


        [Display(Name = "سعر الوحدة")]
        public decimal? UnitPrice { get; set; }





        [Display(Name = "نوع التداول للبيع")]
        public string BuyTradeTypeName { get; set; }


        [Display(Name = "نوع التداول للشراء")]
        public string SellTradeTypeName { get; set; }

        [Display(Name = "المجموعة العلمية")]
        public string ScientificGroupName { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        public decimal Quantity { get; set; }
        public decimal? AddedDiscount { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "الخصم الأساسي")]
        public decimal? MainDiscount { get; set; }

        public decimal? MainDiscountValue { get; set; }
        public decimal? ItemValue { get; set; }
        public decimal? ValueAfterDeduction { get; set; }
        public decimal? ValueAfterTaxes { get; set; }
        public decimal? TaxesValue { get; set; }
        public int? BonusQuantity { get; set; }
        public int? MinQuantity { get; set; }
        public bool? NoVAT { get; set; }

        public int? QuotaQuantity { get; set; }


        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }

        [Display(Name = "نواقص")]
        public bool IsDeficient { get; set; }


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
        [Display(Name = "له تاريخ صلاحية ؟")]
        public bool IsExpired { get; set; }

        [Display(Name = "له رقم تشغيلة ؟")]
        public bool IsBatched { get; set; }

        //Ramy
        public decimal TotalQuantities { get; set; }

        public int? BonusQuantitySum { get; set; }

        public decimal Vat { get; set; }
        public decimal PharmacyPrice { get; set; }

    }
}
