using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class ClientInvoiceHeader : BaseObject
    {
        public int ReceiptTypeId { get; set; }

        [ForeignKey(nameof(ReceiptTypeId))]
        public ReceiptType ReceiptType { get; set; }

        public int ReceiptId { get; set; }

        [Display(Name = "امر الشراء")]
        public int? SellOrderId { get; set; }

        [Display(Name = "امر الشراء")]
        [ForeignKey("SellOrderId")]
        public SellOrderHeader SellOrderHeader { get; set; }

        [Display(Name = "العميل")]
        public int? ClientId { get; set; }


        [Display(Name = "العميل")]
        [ForeignKey("ClientId")]
        public Client Client { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        public bool InvIsBouns { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }


        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public bool? IsDeleted { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }

        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }


    }
}
