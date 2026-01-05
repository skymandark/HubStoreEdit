using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Company : BaseObject
    {
        [Display(Name = "")]
        [Required(ErrorMessage = "")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        public string Abbreviation { get; set; }

        public string Address { get; set; }
        public int CountryId { get; set; }

        [ForeignKey("CountryId")]
        public virtual Country Country { get; set; }

        public int CityId { get; set; }

        [ForeignKey("CityId")]
        public virtual  City City { get; set; }

        public string TaxReg { get; set; }

        public Byte[] Logo { get; set; }


    }
}
