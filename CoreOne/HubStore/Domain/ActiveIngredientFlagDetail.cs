using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ActiveIngredientFlagDetail : BaseObject
    {

        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "اسم الخاصية")]
        [Column(Order = 1)]
        public int  ActiveIngredientFlagDefId { get; set; }


        [ForeignKey(" ActiveIngredientFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public ActiveIngredientFlagDef  ActiveIngredientFlagDef { get; set; }


        [Display(Name = "اسم الخاصية الفرعية")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Required(ErrorMessage = "برجاء ادخال الخاصية الفرعية")]
        [Column(Order = 2)]
        public string SubFlagName { get; set; }


        [Display(Name = "طبيعة الخاصية")]
        [Required(ErrorMessage = "")]
        [Column(Order = 3)]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "طبيعة الخاصية")]
        public FlagNature FlagNature { get; set; }


        [Display(Name = "يتطلب دخول قيمة ؟")]
        [Column(Order = 4)]
        public bool? IsRequired { get; set; }
    }
}
