using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemDiscount : BaseObject
    {
        public int TradeTypeId { get; set; }

        [ForeignKey("TradeTypeId")]
        public virtual TradeType TradeType { get; set; }

        [Display(Name = "")]
        [Required(ErrorMessage = "")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        public bool IsPercent { get; set; }

        [Range(18, 2)]
        public decimal Value { get; set; }

        [Range(18,2)]
        public decimal MinValue { get; set; }

        [Range(18,2)]
        public decimal MaxValue { get; set; }

        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public virtual Item Item { get; set; }
    }
}
