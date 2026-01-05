using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SellOrderHeader:BaseObject
    {
        public int ReceiptTypeId { get; set; }

        [ForeignKey(nameof(ReceiptTypeId))]
        public ReceiptType ReceiptType { get; set; }

        public int ReceiptId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }
        public int ClientId{ get; set; }

        [ForeignKey("ClientId")]
        public Client Client  { get; set; }
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string Reference { get; set; }
        public string ClientPurchaseOrderId { get; set; }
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
        public decimal NetValue { get; set; }
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int? BranchId { get; set; }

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
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string ClientDelegate { get; set; }

        public bool? Closed { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }

        public bool  IsRevised { get; set; }

        public int? OrdersStatusDefId { get; set; }

        [ForeignKey("OrdersStatusDefId")]
        public OrdersStatusDef OrdersStatusDef  { get; set; }




        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }

    }
}
