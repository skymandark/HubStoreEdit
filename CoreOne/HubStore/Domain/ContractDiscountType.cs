using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ContractDiscountType : BaseObject
    {
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Required]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        public ICollection<Client> Clients { get; set; }
    }
}
