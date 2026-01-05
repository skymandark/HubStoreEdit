using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class FlagNature : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "نوع الخاصية")]
        [Required(ErrorMessage = "برجاء ادخال نوع الخاصية")]
        [Column(Order = 1)]
        public string FlagNatureName { get; set; }
    }
}