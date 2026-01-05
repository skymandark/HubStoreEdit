using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class ClientSubCategory : BaseObject
    {
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Required]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        public int? ClientCategoryId { get; set; }

        [ForeignKey(nameof(ClientCategoryId))]
        public ClientCategory ClientCategory { get; set; }
    }
}
