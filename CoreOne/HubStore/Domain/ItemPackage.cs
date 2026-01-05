using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemPackage : BaseObject
    {
        public int ItemId { get; set; }
        public int PackageCount { get; set; }
        public int PackageId { get; set; }
        public bool IsDefault { get; set; }
        public int PackageTransactionTypeId { get; set; }
        public int LevelId { get; set; }

        // relation
        [ForeignKey("ItemId")] 
        public Item Item { get; set; }

        [ForeignKey("PackageId")]
        public Package Package { get; set; }

        [ForeignKey("PackageTransactionTypeId")]
        public PackageTransactionType PackageTransactionType { get; set; }
        
    }
}
