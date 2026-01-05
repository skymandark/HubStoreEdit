using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemsStockArea : BaseObject
    {
        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public virtual Item Item { get; set; }


        public int StockAreaId { get; set; }

        [ForeignKey("StockAreaId")]
        public virtual ItemsStockArea ItemsStockAreas { get; set; }

    }
}
