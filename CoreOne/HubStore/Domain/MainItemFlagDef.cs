using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class MainItemFlagDef : BaseObject
    {
        [Display(Name = "نوع الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار نوع الخاصية")]
        public int FlagNatureId { get; set; }

        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public virtual FlagNature FlagNature { get; set; }


        [Display(Name = "طبيعة الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار طبيعة الخاصية")]
        public int FlagTypeId { get; set; }

        [Display(Name = "طبيعة الخاصية")]
        [ForeignKey("FlagTypeId")]
        public virtual FlagType FlagType { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية")]
        [Column(Order = 1)]
        public string MainItemFlagDefName { get; set; }

    }
}
