using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class StockOutHeader : BaseObject
    {
        public int ReceiptTypeId { get; set; }

        [ForeignKey(nameof(ReceiptTypeId))]
        public ReceiptType ReceiptType { get; set; }

        public int ReceiptId { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "الفرع")]
        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        [ForeignKey("BranchStockId")]
        public BranchStock BranchStock { get; set; }

        [Display(Name = "امر البيع")]
        public int? SellOrderId { get; set; }


        [Display(Name = "امر البيع")]
        [ForeignKey("SellOrderId")]
        public SellOrderHeader SellOrderHeader { get; set; }


        [Display(Name = "كود العميل")]
        public int? ClientId { get; set; }


        [Display(Name = "العميل")]
        [ForeignKey("ClientId")]
        public Client Client { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]

        public DateTime DocDate { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? InvoiceIssued { get; set; }
        public int? ToBranch { get; set; }

        public int TransactionTypeId { get; set; }


        [ForeignKey("TransactionTypeId")]
        public TransactionType TransactionType { get; set; }

        public bool IsRevised { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        public int JournalIdOut { get; set; }

        public int? TransferOrderId { get; set; }

        [ForeignKey("TransferOrderId")]
        public TransferOrderHeader TransferOrderHeader { get; set; }

        public bool IsReviewed { get; set; }

        //public bool IsPharmacyWritten { get; set; }
    }
}
