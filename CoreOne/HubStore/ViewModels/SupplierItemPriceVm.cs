using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierItemPriceVm
    {
        public int BaseId { get; set; }

        [Display(Name = "كود المورد")]
        [Required(ErrorMessage = "برجاء ادخال كود المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "اسم المورد")]
        public string SupplierName { get; set; }

        //public List<SupplierItemPriceDto> SupplierItemPriceList { get; set; }
        public List<SupplierItemPriceDto> SupplierItemPriceList { get; set; }



        public int SupplierItemId { get; set; }

        public List<Supplier>  SupplierList { get; set; }
        public Supplier  Supplier { get; set; }

        [Display(Name = "كود الصنف")]
        [Required(ErrorMessage = "برجاء ادخال كود الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

        public List<Item> ItemList { get; set; }
        public Item Item { get; set; }

        [Display(Name = "أقل كمية للطلب")]
        public int? MinQuantity { get; set; }

        [Display(Name = "سعر المورد")]
        public decimal? Price { get; set; }

        [Display(Name = "تاريخ سريان السعر")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "برجاء ادخال التاريخ")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime StartDate { get; set; }

        [Display(Name = "تاريخ نهاية السعر")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "خصم أساسي")]
        public decimal? MainDiscount { get; set; }

        [Display(Name = "خصم إضافي")]
        public decimal? AddedDiscount { get; set; }

        public SupplierItemPrice SupplierItemPrice { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }


    public class SupplierItemPriceDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }
        public int? ActiveIngredientId { get; set; }
        public string ActiveIngredientName { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? MainDiscount { get; set; }
        public decimal? AddedDiscount { get; set; }
        public int? SupplierItemPriceId { get; set; }
        public int? SupplierId { get; set; }
        public int? MinQuantity { get; set; }
        public DateTime? StartDate { get; set; }
        public string SupplierName { get; set; }
        public int VandorId { get; set; }
        public string VendorName { get; set; }
        public int SupplierItemId { get; set; }



        //public string SupplierName { get; set; }
        //public decimal? SupplierPrice { get; set; }
        //public decimal? SupplierMainDiscount { get; set; }
        //public decimal? SupplierAddedDiscount { get; set; }

    }
}
