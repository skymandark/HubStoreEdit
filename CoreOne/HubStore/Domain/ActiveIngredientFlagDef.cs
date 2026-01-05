using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ActiveIngredientFlagDef : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية")]
        [Column(Order = 1)]
        public string ActiveIngredientFlagDefName { get; set; }


        [Display(Name = "بسيطة أم مركبة")]
        [Column(Order = 2)]
        public bool? IsComplex { get; set; }

        [Display(Name = "عدد القيم")]
        [Column(Order = 3)]
        public int? ValueNum { get; set; }
    }
}
