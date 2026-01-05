using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class District : BaseObject
    {
        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء ادخال اسم المنطقة بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "المنطقة بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        [Column(Order = 3)]
        public int CityId { get; set; }

        [ForeignKey("CityId")]
        public City City { get; set; }

        public ICollection<Branch> Branches { get; set; }

        public ICollection<Client> Clients { get; set; }
    }
}
