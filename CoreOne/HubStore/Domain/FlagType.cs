using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class FlagType : BaseObject
    {
        [Required(ErrorMessage = "برجاء ادخال طبيعة الخاصية")]
        [Display(Name = "طبيعة الخاصية")]
        public string FlagTypeName { get; set; }
    }
}
