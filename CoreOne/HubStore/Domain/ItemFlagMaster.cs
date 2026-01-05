using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ItemFlagMaster : BaseObject
    {
        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية")]
        [Column(Order = 1)]
        public string FlagMasterName { get; set; }

        [Required(ErrorMessage = "برجاء اختيار طبيعة الخاصية")]
        public int FlagNatureId { get; set; }

        [ForeignKey("FlagNatureId")]
        public FlagNature FlagNature { get; set; }


        [Display(Name = "عدد القيم")]
        public int? FlagCount { get; set; }

    }
}
