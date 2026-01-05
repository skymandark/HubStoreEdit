using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SectionFlagType : BaseObject
    {
        [Display(Name = "القسم الرئيسى")]
        [Required(ErrorMessage = "برجاء اختيار القسم ")]
        [Column(Order = 1)]
        public int SectionId { get; set; }


        [ForeignKey("SectionId")]
        [Display(Name = "القسم الرئيسى")]
        public Section Section { get; set; }


        [Column(Order = 2)]
        [Display(Name = "نوع الخاصية")]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public virtual FlagNature FlagNature { get; set; }


        [Column(Order = 3)]
        [Display(Name = "طبيعة الخاصية")]
        public int FlagTypeId { get; set; }


        [ForeignKey("FlagTypeId")]
        [Display(Name = "طبيعة الخاصية")]
        public virtual FlagType FlagType { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار الخاصية")]
        [Column(Order = 4)]
        public int SectionFlagDefId { get; set; }


        [ForeignKey("SectionFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public SectionFlagDef SectionFlagDef { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Column(Order = 5)]
        public int SectionFlagDetailId { get; set; }


        [ForeignKey("SectionFlagDetailId")]
        [Display(Name = "اسم الخاصية")]
        public SectionFlagDetail SectionFlagDetail { get; set; }


        [Display(Name = "الاسم")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 6)]
        public string FlagText { get; set; }


        [Display(Name = "القيمة")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 7)]
        public string FlagTextValue { get; set; }
    }
}
