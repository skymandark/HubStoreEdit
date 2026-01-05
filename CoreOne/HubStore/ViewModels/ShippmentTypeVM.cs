using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ShippmentTypeVM
    {
        public int BaseId { get; set; }

        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "الاسم بالانجليزي")]
        public string NameEng { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }
    }
}
