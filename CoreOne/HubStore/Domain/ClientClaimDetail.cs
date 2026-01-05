using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class ClientClaimDetail : BaseObject
    {
        public int ClientClaimId { get; set; }
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public int? TransactionTypeId { get; set; }
        public int? DocId { get; set; }
        public int? SellOrderId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ContentValue { get; set; }

        public int? ItemsCount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ItemsValue { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string Remarks { get; set; }


        [ForeignKey("ClientClaimId")]
        public ClientClaimHeader ClientClaimHeader { get; set; }

        [ForeignKey("ContentTypeId")]
        public ClientClaimContent ClientClaimContent { get; set; }

        [ForeignKey("TransactionTypeId")]
        public TransactionType TransactionType { get; set; }

        [ForeignKey("SellOrderId")]
        public SellOrderHeader SellOrderHeader { get; set; }
    }
}
