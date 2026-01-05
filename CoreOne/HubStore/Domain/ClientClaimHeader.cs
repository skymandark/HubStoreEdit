using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class ClientClaimHeader : BaseObject
    {
        public int ClientId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        public DateTime EntryDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? InvoiceTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ReturnTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DeductionTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalAfterDeduction { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string Remarks { get; set; }

        public bool? IsClosed { get; set; }

        [ForeignKey("ClientId")]
        public Client Client { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal CashValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChequeValue { get; set; }

        public int JournalIdOut { get; set; }

    }
}
