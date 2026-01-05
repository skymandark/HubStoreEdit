using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemActiveingred : BaseObject
    {

        public int ItemId { get; set; }

        public int ActiveIngId { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string ActiveIngredientConcentrate { get; set; }

        //-----------------------------
        //Relationships
        [ForeignKey("ItemId")]
        public Item Item { get; set; }
        [ForeignKey("ActiveIngId")]
        public ActiveIngredient ActiveIngredient { get; set; }

    }
}
