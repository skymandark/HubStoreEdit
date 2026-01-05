using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemFlagValue : BaseObject
    {
        [Display(Name = "اسم الخاصية")]
        public int ItemFlagDetailId { get; set; }

        [ForeignKey("ItemFlagDetailId")]
        [Display(Name = "اسم الخاصية")]
        public ItemFlagDetail ItemFlagDetail { get; set; }

        [Display(Name = "الصنف")]
        public int ItemId { get; set; }


        [ForeignKey("ItemId")]
        [Display(Name = "الصنف")]
        public Item Item { get; set; }



        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "القيمة")]
        public string FlagValue { get; set; }
    }
}
