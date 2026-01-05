using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class CarCostDef : BaseObject
    {
        [Display(Name = "الإسم بالعربية")]
        public string NameArab { get; set; }

        [Display(Name = "الإسم بالإنجليزية")]
        public string NameEng { get; set; }
    }
}
