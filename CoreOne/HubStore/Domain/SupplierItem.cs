using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierItem : BaseObject
    {
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public virtual Item Item { get; set; }

        public int SupplyPeriodTypeId { get; set; }

        [ForeignKey("SupplyPeriodTypeId")]
        public virtual SupplyPeriodType SupplyPeriodType { get; set; }

        public int SupplyPeriod { get; set; }

    }
}
