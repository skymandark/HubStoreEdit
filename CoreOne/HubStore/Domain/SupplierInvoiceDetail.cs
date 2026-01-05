using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierInvoiceDetail : BaseObject
    {
        public int InvoiceHeaderId { get; set; }

        [ForeignKey("InvoiceHeaderId")]
        public SupplierInvoiceHeader InvoiceHeader { get; set; }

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


        [ForeignKey(nameof(TransactionTypeId))]
        public TransactionType TransactionType { get; set; }

        public int TransactionTypeId { get; set; }
        public int TransactionId { get; set; }
        public int TransactionDetailId { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string BatchNumber { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public int BonusQuantity { get; set; }

    }
}
