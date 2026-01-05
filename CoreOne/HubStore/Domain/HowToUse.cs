using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class HowToUse : BaseObject
    {
        [Display(Name = "الاسم")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "بالانجليزي")]
        public string NameEng { get; set; }
    }
}
