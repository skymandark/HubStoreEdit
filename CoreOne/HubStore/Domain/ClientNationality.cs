using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ClientNationality : BaseObject
    {
        [Display(Name = "جنسية العميل بالعربية")]
        [Required(ErrorMessage = "برجاء ادخال اسم جنسية العميل بالعربية")]
        public string NameArab { get; set; }

        [Display(Name = "جنسية العميل بالانجليزية")]
        public string NameEng { get; set; }
    }
}
