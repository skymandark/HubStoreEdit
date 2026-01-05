using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class VendorsVm
    {
        public int BaseId { get; set; }
        [Display(Name = "الإسم بالعربية")]
        [Required(ErrorMessage = "من فضلك ادخل الإسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [Display(Name = "الإسم بالإنجليزية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        [Display(Name = "كود المصنع")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string VendorCode { get; set; }
    }
}
