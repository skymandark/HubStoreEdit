using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierItemVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int Quantity { get; set; }



        public decimal? MainDiscount { get; set; }
        public decimal? MainDiscountValue { get; set; }

        public decimal? QuantityDiscount { get; set; }
        public decimal? QuantityDiscountValue { get; set; }

        public decimal? AddedDiscount { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public decimal? ValueAfterDeduction { get; set; }

        public bool? VatIncluded { get; set; }
        public decimal? TaxesValue { get; set; }
        public decimal? ValueAfterTaxes { get; set; }

        public decimal? ItemValue { get; set; }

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


        [Display(Name = "وحده شراء")]
        public string BuyMainPackageName { get; set; }
        public int BuyMainPackageId { get; set; }

        [Display(Name = "محتوي وحده الشراء")]
        public string BuySubPackageName { get; set; }


        [Display(Name = "سعر الوحدة")]
        public decimal? UnitPrice { get; set; }


        [Display(Name = "نوع التداول للبيع")]
        public string BuyTradeTypeName { get; set; }


        [Display(Name = "نوع التداول للشراء")]
        public string SellTradeTypeName { get; set; }


        [Display(Name = "الاسم العلمي")]
        public string ScientificName { get; set; }

        [Display(Name = "المجموعة العلمية")]
        public string ScientificGroupName { get; set; }

    }
}
