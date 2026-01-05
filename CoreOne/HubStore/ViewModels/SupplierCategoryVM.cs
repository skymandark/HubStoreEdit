using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierCategoryVM
    {
        public int BaseId { get; set; }

        [Display(Name = " نوع المورد")]
        [Required(ErrorMessage = "برجاء ادخال نوع المورد بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = " نوع المورد بالانجليزية")]
        public string Name_Eng { get; set; }

        public string Notes { get; set; }
    }
}
