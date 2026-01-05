using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class StockInReturnDetail : BaseObject
    {
        [Display(Name = "كود")]
        public int StockInReturnHeaderId { get; set; }

        [ForeignKey("StockInReturnHeaderId")]
        public StockInReturnHeader StockInReturnHeader { get; set; }

        public int? StockInHeaderId { get; set; }
        [ForeignKey("StockInHeaderId")]
        public StockInHeader StockInHeader { get; set; }


        public int? PurchaseOrderHeaderId { get; set; }
        [ForeignKey("PurchaseOrderHeaderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }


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

        [Display(Name = "كمية اذن الاستلام")]
        public int? StockInQuantity { get; set; }


        [Display(Name = "كمية الارتجاع")]
        public int? Quantity { get; set; }


        // Unique properties


        [Display(Name = "السعر")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        [StringLength(100)]
        public string BatchNumber { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "سعر الجمهور")]
        public decimal ConsumerPrice { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }


        [Display(Name = "القيمة")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Value { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }


        [Display(Name = "كمية البونص من اذن الاستلام")]
        public int? StockInQuantityBonus { get; set; }


        [Display(Name = "كمية ارتجاع البونص")]
        public int? BonusQuantity { get; set; }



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
