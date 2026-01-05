using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ContactPersonTypes : BaseObject
    {
        [StringLength(100)]
        public string NameArab { get; set; }

        [StringLength(100)]
        public string NameEng { get; set; }
    }
}
