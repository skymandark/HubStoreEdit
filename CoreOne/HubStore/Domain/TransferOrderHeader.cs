using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class TransferOrderHeader : BaseObject
    {
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string Reference { get; set; }


        public int FromBranchId { get; set; }

        public int ToBranchId { get; set; }

        public bool Closed { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public int ShipmentTypeId { get; set; }
        public int TransferOrderStatusId { get; set; }

        //public bool IsPharmacyWritten { get; set; }

        [ForeignKey(nameof(ReceiptTypeId))]
        public ReceiptType ReceiptType { get; set; }

        [ForeignKey(nameof(ShipmentTypeId))]
        public ShipmentType ShipmentType { get; set; }

        [ForeignKey(nameof(TransferOrderStatusId))]
        public TransferOrderStatus TransferOrderStatus { get; set; }

    }
}
