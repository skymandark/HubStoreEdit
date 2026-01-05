using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class MainItemFlagDetail : BaseObject
    {
        [Display(Name = "نوع الخاصية")]
        [Column(Order = 1)]
        [Required(ErrorMessage = "برجاء اختيار نوع الخاصية")]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public FlagNature FlagNature { get; set; }


        [Display(Name = "طبيعة الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار طبيعة الخاصية")]
        [Column(Order = 2)]
        public int FlagTypeId { get; set; }

        [ForeignKey("FlagTypeId")]
        [Display(Name = "طبيعة الخاصية")]
        public virtual FlagType FlagType { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار اسم الخاصية")]
        [Column(Order = 3)]
        public int MainItemFlagDefId { get; set; }


        [ForeignKey("MainItemFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public MainItemFlagDef MainItemFlagDef { get; set; }


        [Display(Name = "الخاصية الفرعية ")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية الفرعية")]
        [Column(Order = 4)]
        public string MainItemFlagDetailsName { get; set; }


        [Display(Name = "عدد الخصائص المطلوبة")]
        [Column(Order = 5)]
        public int? FlagTypeCount { get; set; }


        [Display(Name = "يتطلب دخول قيمة؟")]
        [Column(Order = 6)]
        public bool? IsRequired { get; set; }
    }
}
