using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CoreOne;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.Domain
{
    public class StockInDetail:BaseObject
    {
        [Display(Name = "كود")]
        public int StockInId { get; set; }

        [ForeignKey("StockInId")]
        public StockInHeader StockInHeader { get; set; }

        [Display(Name = "مسلسل")]
        public int Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }


        [ForeignKey("ItemId")]
        public Item Item { get; set; }


        [Display(Name = "الوحده")]
        public int ItemPackageId { get; set; }


        [ForeignKey("ItemPackageId")]
        public ItemPackage ItemPackage { get; set; }

        [Display(Name = "كمية الامر")]
        public int PurchaseOrderQuantity { get; set; }


        [Display(Name = "الكمية المستلمة")]
        public int? QuantityReceived { get; set; }



        [Display(Name = "كمية البونص")]
        public int? BonusQuantity { get; set; }

        [Display(Name = "كمية البونص المستلمة")]
        public int? BonusReceived { get; set; }

        [Display(Name = "ملاحظات البونص")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string BonusComment { get; set; }



        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }


        [Display(Name = "ملاحظات عربي")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }


        // Unique properties


        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        [StringLength(100)]
        public string BatchNumber { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "سعر الجمهور")]
        public decimal ConsumerPrice { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

    }
}
