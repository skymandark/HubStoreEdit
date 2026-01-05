using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PurchaseOrderReturnHeader : BaseObject
    {
        [Display(Name = "امر الشراء")]
        public int PurchaseOrderId { get; set; }

        [Display(Name = "امر الشراء")]
        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }


        [Display(Name = "المورد")]
        public int SupplierId { get; set; }


        [Display(Name = "المورد")]
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }


        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "الفرع")]
        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }


        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        [ForeignKey("BranchStockId")]
        public BranchStock BranchStock { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }


        public bool? IsDeleted { get; set; }

        public bool? Claimed { get; set; }


        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }


        public int? ReturnReasonId { get; set; }

        [ForeignKey("ReturnReasonId")]
        public ReturnReason ReturnReason { get; set; }


        public int JournalIdOut { get; set; }

    }
}
