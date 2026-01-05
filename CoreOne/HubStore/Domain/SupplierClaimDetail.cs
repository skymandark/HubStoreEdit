using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class SupplierClaimDetail : BaseObject
    {
        public int SupplierClaimId { get; set; }
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public int? DocId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SupplierClaimDocTypeId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ContentValue { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string Remarks { get; set; }

        public int? ItemsCount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ItemsValue { get; set; }


        [ForeignKey("SupplierClaimId")]
        public SupplierClaimHeader SupplierClaimHeader { get; set; }


        [ForeignKey("ContentTypeId")]
        public SupplierClaimContent SupplierClaimContent { get; set; }

        [ForeignKey("SupplierClaimDocTypeId")]
        public SupplierClaimDocType SupplierClaimDocType { get; set; }

        [ForeignKey("PurchaseOrderId")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }

    }
}
