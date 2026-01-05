using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemFlag:BaseObject
    {
        public int ItemId { get; set; }
        public int FlagId { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }

        [ForeignKey("FlagId")]
        public ItemFlagDef ItemFlagDef { get; set; }
    }
}
