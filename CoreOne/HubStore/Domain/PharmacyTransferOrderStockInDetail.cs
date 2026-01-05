using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PharmacyTransferOrderStockInDetail : BaseObject
    {
        [Display(Name = "كود")]
        public int PharmacyTransferOrderStockInHeaderId { get; set; }

        [ForeignKey(nameof(PharmacyTransferOrderStockInHeaderId))]
        public PharmacyTransferOrderStockInHeader PharmacyTransferOrderStockInHeader { get; set; }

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

        [Display(Name = "كمية")]
        public int Quantity { get; set; }

        [Display(Name = "كمية الإستلام")]
        public int? StockInQty { get; set; }


        [Display(Name = "كمية البونص")]
        public int? BonusQuantity { get; set; }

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


        [Column(TypeName = "decimal(18,2)")]
        public decimal MainDiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MainDiscountPercent { get; set; }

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

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string BatchNumber { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "سعر الجمهور")]
        public decimal ConsumerPrice { get; set; }
    }
}
