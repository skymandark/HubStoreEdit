using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class StockInHeaderB : BaseObject
    {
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
        public int PurchaseOrderId { get; set; }


        //[Display(Name = "امر الشراء")]
        //[ForeignKey("PurchaseOrderId")]
        //public SellOrder PurchaseOrderHeaderB { get; set; }


        [Display(Name = "المورد")]
        public int SupplierId { get; set; }


        [Display(Name = "المورد")]
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? InvoiceIssued { get; set; }

    }
}
