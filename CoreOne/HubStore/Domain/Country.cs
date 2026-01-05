using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Country : BaseObject
    {
        [Display(Name = "الدولة")]
        [Required(ErrorMessage = "برجاء ادخال اسم الدولة بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "الدولة بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        [Display(Name = "المفتاح البريدي")]
        [Column(Order = 3)]
        public string ZipCode { get; set; }

        [Display(Name = "اختصار اسم الدولة بالانجليزية")]
        [Column(Order = 4)]
        public string ShortEngName { get; set; }

        public ICollection<City> Cities { get; set; }
        public ICollection<Supplier> Supplieres { get; set; }
    }
}
