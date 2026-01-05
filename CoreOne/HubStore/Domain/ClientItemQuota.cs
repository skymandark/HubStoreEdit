using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ClientItemQuota : BaseObject
    {
        public int ItemId { get; set; }

        public int ClientId { get; set; }

        public int QuotaQuantity { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime FromDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime ToDate { get; set; }


        [ForeignKey(nameof(ItemId))]
        public Item Item { get; set; }

        [ForeignKey(nameof(ClientId))]
        public Client Client { get; set; }
    }
}
