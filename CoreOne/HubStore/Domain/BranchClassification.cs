using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class BranchClassification : BaseObject
    {

        [Display(Name = "الاسم")]
        [Required(ErrorMessage = "برجاء ادخال الاسم ")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }


        [Display(Name = "الاسم انجليزي")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

    }
}
