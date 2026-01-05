using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class TradePolicy : BaseObject
    {
        [Display(Name = "النوع")]
        [Required(ErrorMessage = "برجاء ادخال اسم النوع بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "النوع بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        public ICollection<Supplier> Supplieres { get; set; }
    }
}
