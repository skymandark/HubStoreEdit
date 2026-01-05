using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SubItemFlagDetail : BaseObject
    {
        [Display(Name = "نوع الخاصية")]
        [Column(Order = 1)]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public FlagNature FlagNature { get; set; }


        [Display(Name = "طبيعة الخاصية")]
        [Column(Order = 2)]
        public int FlagTypeId { get; set; }

        [ForeignKey("FlagTypeId")]
        [Display(Name = "طبيعة الخاصية")]
        public virtual FlagType FlagType { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "اسم الخاصية")]
        [Column(Order = 3)]
        public int SubItemFlagDefId { get; set; }


        [ForeignKey("SubItemFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public SubItemFlagDef SubItemFlagDef { get; set; }


        [Display(Name = "الخاصية الفرعية ")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية الفرعية")]
        [Column(Order = 4)]
        public string SubItemFlagDetailsName { get; set; }


        [Display(Name = "عدد الخصائص المطلوبة")]
        [Column(Order = 5)]
        public int? FlagTypeCount { get; set; }

        [Display(Name = "يتطلب دخول قيمة ؟")]
        [Column(Order = 6)]
        public bool? IsRequired { get; set; }
    }
}
