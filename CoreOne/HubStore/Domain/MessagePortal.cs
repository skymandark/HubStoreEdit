using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class MessagePortal : BaseObject
    {
        [Display(Name = "الرسالة باللغة العربية")]
        [Required(ErrorMessage = "برجاء الادخال")]
        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        public string TextArab { get; set; }

        [Display(Name = "الرسالة باللغة الانجليزية")]
        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        public string TextEng { get; set; }

        public int MessagePortalTypeId { get; set; }

        [ForeignKey(nameof(MessagePortalTypeId))]
        public MessagePortalType MessagePortalType { get; set; }
    }
}
