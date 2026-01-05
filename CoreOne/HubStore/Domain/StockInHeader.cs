using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreOne.HubStore.Domain
{
    public class StockInHeader:BaseObject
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

        [Display(Name = "امر الشراء")]
        public int? PurchaseOrderId { get; set; }


        [Display(Name = "امر الشراء")]
        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }


        [Display(Name = "المورد")]
        public int? SupplierId { get; set; }


        [Display(Name = "المورد")]
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? InvoiceIssued { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }

        public int? TransferOrderId { get; set; }

        public int TransactionTypeId { get; set; }

        public int? StockOutHeaderId { get; set; }


        [ForeignKey("TransferOrderId")]
        public TransferOrderHeader TransferOrderHeader { get; set; }


        [ForeignKey(nameof(TransactionTypeId))]
        public TransactionType TransactionType { get; set; }



        [ForeignKey("StockOutHeaderId")]
        public StockOutHeader StockOutHeader { get; set; }



    }
}
