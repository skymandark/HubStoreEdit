using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierInvoiceHeader : BaseObject
    {
        public int ReceiptTypeId { get; set; }

        [ForeignKey(nameof(ReceiptTypeId))]
        public ReceiptType ReceiptType { get; set; }

        public int ReceiptId { get; set; }

        [Display(Name = "امر الشراء")]
        public int? PurchaseOrderId { get; set; }


        [Display(Name = "امر الشراء")]
        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }


        [Display(Name = "المورد")]
        public int SupplierId { get; set; }


        [Display(Name = "المورد")]
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? Claimed { get; set; }

        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }


        public int JournalIdOut { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ReceiveDate { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
    

    }
}
