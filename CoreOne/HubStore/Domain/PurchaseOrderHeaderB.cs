using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PurchaseOrderHeaderB : BaseObject
    {
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }

        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }

        public int OrderNo { get; set; }
        public long? InvoiceId { get; set; }

        public int StatusId { get; set; }

        [ForeignKey("StatusId")]
        public Status Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? VatPercent { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal NetAfterTax { get; set; }

        public bool CreditPayment { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }

        public int? PaymentPeriodDays { get; set; }

        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        [ForeignKey("BranchStockId")]
        public BranchStock BranchStock { get; set; }

        public int? ShipmentTypeId { get; set; }

        [ForeignKey("ShipmentTypeId")]
        public ShipmentType ShipmentType { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }

        //public bool DirectShipping { get; set; }

        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public bool? Closed { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }
    }
}
