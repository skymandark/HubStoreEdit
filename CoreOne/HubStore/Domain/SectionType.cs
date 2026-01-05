using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class SectionType : BaseObject
    {
        [StringLength(100)]
        public string NameArab { get; set; }

        [StringLength(100)]
        public string NameEng { get; set; }
    }
}
