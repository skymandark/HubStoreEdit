using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SectionTypeVm
    {
        public int BaseId { get; set; }

        [Display(Name ="نوع القسم بالعربية")]
        [Required(ErrorMessage = "من فضلك ادخل نوع القسم بالعربية")]
        public string NameArab { get; set; }

        [Display(Name = "نوع القسم بالإنجليزية")]
        public string NameEng { get; set; }
    }
}
