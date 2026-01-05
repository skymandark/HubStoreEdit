using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class MainItemFlagType : BaseObject
    {
        [Display(Name = "القسم الفرعى")]
        [Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        [Column(Order = 1)]
        public int MainItemId { get; set; }

        [ForeignKey("MainItemId")]
        [Display(Name = "القسم الفرعى")]
        public virtual MainItem MainItem { get; set; }


        [Column(Order = 2)]
        [Display(Name = "نوع الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار نوع الخاصية")]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public virtual FlagNature FlagNature { get; set; }


        [Column(Order = 3)]
        [Display(Name = "طبيعة الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار طبيعة الخاصية")]
        public int FlagTypeId { get; set; }


        [ForeignKey("FlagTypeId")]
        [Display(Name = "طبيعة الخاصية")]
        public virtual FlagType FlagType { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار الخاصية")]
        [Column(Order = 4)]
        public int MainItemFlagDefId { get; set; }


        [ForeignKey("MainItemFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public virtual MainItemFlagDef MainItemFlagDef { get; set; }


        [Display(Name = "اسم الخاصية الفرعية")]
        [Column(Order = 5)]
        [Required(ErrorMessage = "برجاء اختيار الخاصية الفرعية")]
        public int MainItemFlagDetailId { get; set; }


        [ForeignKey("MainItemFlagDetailId")]
        [Display(Name = "اسم الخاصية الفرعية")]
        public virtual MainItemFlagDetail MainItemFlagDetail { get; set; }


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
