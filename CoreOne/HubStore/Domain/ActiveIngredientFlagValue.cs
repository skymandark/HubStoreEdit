using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ActiveIngredientFlagType : BaseObject
    {
        [Display(Name = "القسم الفرعى")]
        [Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        [Column(Order = 1)]

        public int ActiveIngredientId { get; set; }

        [ForeignKey("ActiveIngredientId")]
        [Display(Name = "القسم الفرعى")]

        public ActiveIngredient ActiveIngredient { get; set; }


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
        public int ActiveIngredientFlagDefId { get; set; }


        [ForeignKey("ActiveIngredientFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public ActiveIngredientFlagDef ActiveIngredientFlagDef { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Column(Order = 5)]
        public int ActiveIngredientFlagDetailId { get; set; }


        [ForeignKey("ActiveIngredientFlagDetailId")]
        [Display(Name = "اسم الخاصية")]
        public ActiveIngredientFlagDetail ActiveIngredientFlagDetail { get; set; }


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
