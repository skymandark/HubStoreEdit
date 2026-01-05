using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ScientificGroup : BaseObject
    {
        [Display(Name = "")]
        [Required(ErrorMessage = "")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }
    }
}
