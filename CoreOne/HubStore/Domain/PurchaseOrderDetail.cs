using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PurchaseOrderDetail : BaseObject
    {
        public int PurchaseOrderId { get; set; }

        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }

        public int? Serial { get; set; }

        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; }

        public int ItemPackageId { get; set; }

        [ForeignKey("ItemPackageId")]
        public ItemPackage ItemPackage { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }


        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal? MainDiscountPercent { get; set; }

        public decimal? MainDiscountValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? AddedDiscountPercent { get; set; }

        public decimal? AddedDiscountValue { get; set; }

        public int? BonusQuantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? VatValue { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal? NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        //public bool? IsNew { get; set; }
        //public bool? IsZeroStock { get; set; }


        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }

    }
}
