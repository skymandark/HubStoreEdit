using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Domain;

namespace HubStore.VM
{
    public class StockInHeaderVM
    {
        [Display(Name = "الفرع")]
        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }
        [Display(Name = "الفرع")]
        public int BranchId { get; set; }
        [Display(Name = "امر الشراء")]
        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }
        [Display(Name = "امر الشراء")]
        public int PurchaseOrderId { get; set; }

        [Display(Name = "المورد")]
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
        [Display(Name = "المورد")]
        public int SupplierId { get; set; }
        [Display(Name = "تاريخ الادخال")]

        public DateTime? EntryDate { get; set; }
        public DateTime DocDate { get; set; }
        public int? DocHeaderId { get; set; }
    }
}
