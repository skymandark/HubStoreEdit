using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class StockOutReturnDetail : BaseObject
    {
        [Display(Name = "كود")]
        public int StockOutReturnHeaderId { get; set; }

        [ForeignKey("StockOutReturnHeaderId")]
        public StockOutReturnHeader StockOutReturnHeader { get; set; }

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
        public int? Quantity { get; set; }




        [Display(Name = "القيمة")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Value { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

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


        public int? StockOutHeaderId { get; set; }

        [ForeignKey("StockOutHeaderId")]
        public StockOutHeader StockOutHeader { get; set; }


        [Display(Name = "كمية اذن الصرف")]
        public int? StockOutQuantity { get; set; }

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

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

    }
}
