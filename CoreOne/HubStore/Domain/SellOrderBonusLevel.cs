using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SellOrderBonusLevel : BaseObject
    {

        public int ItemId { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime FromDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime ToDate { get; set; }

        public int Quantity { get; set; }

        public int BonusQuantity { get; set; }


        [ForeignKey(nameof(ItemId))]
        public Item Item { get; set; }

    }
}
