using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemFlagDetail : BaseObject
    {
        [Display(Name = "نوع الخاصية")]
        public int? FlagTypeId { get; set; }

        [ForeignKey("FlagTypeId")]
        [Display(Name = "نوع الخاصية")]
        public FlagType FlagType { get; set; }

        [Display(Name = "اسم الخاصية")]
        public int ItemFlagMasterId { get; set; }

        [Display(Name = "اسم الخاصية")]
        [ForeignKey("ItemFlagMasterId")]
        public ItemFlagMaster ItemFlagMaster { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "اسم الخاصية الفرعية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية الفرعية")]
        public string FlagDetailName { get; set; }


        [Display(Name = "يتطلب ادخالها؟")]
        public bool? IsRequired { get; set; }

    }
}
