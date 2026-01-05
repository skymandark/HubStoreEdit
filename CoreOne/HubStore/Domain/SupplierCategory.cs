using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierCategory: BaseObject
    {
        [Display(Name = " نوع المورد")]
        [Required(ErrorMessage = "برجاء ادخال نوع المورد بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = " نوع المورد بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        public ICollection<Supplier> Suppliers { get; set; }
    }
}
