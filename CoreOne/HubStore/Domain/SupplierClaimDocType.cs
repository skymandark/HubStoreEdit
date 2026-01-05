using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class SupplierClaimDocType : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string NameArab { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string NameEng { get; set; }
    }
}
