using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PurchaseOrderReturnDetail : BaseObject
    {
        [Display(Name = "كود")]
        public int PoReturnId { get; set; }

        [ForeignKey("PoReturnId")]
        public PurchaseOrderReturnHeader PurchaseOrderReturnHeader { get; set; }

        [Display(Name = "مسلسل")]
        public int Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }

        [Display(Name = "الوحده")]
        public int PackageId { get; set; }

        [ForeignKey("PackageId")]
        public Package Package { get; set; }

        [Display(Name = "كمية الامر")]
        public int? Quantity { get; set; }

        [Display(Name = "السعر")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [Display(Name = "القيمة")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Value { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int? BonusQuantity { get; set; }

    }
}
