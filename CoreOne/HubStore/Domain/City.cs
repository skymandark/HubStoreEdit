using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class City:BaseObject
    {
        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء ادخال اسم المدينة بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "المدينة بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        [Display(Name = "الدولة")]
        [Required(ErrorMessage = "برجاء تحديد الدولة ")]
        [Column(Order = 3)]
        public int CountryId { get; set; }

        [ForeignKey("CountryId")]
        public Country Country { get; set; }

        public ICollection<District> Districts { get; set; }

        public ICollection<Branch> Branches { get; set; }

        public ICollection<Supplier> Supplieres { get; set; }

        public ICollection<Client> Clients { get; set; }
    }
}
