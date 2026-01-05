using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PharmacyGlobalTransferOrderDetail : BaseObject
    {
        public int PharmacyGlobalTransferHeaderId { get; set; }

        public int Serial { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OutQuantity { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        public int ItemId { get; set; }


        //Relations
        [ForeignKey(nameof(PharmacyGlobalTransferHeaderId))]
        public PharmacyGlobalTransferHeader PharmacyGlobalTransferHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public Item Item { get; set; }
    }
}
