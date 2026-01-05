using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PosFinTransType : BaseObject
    {
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string TransTypeName { get; set; }
    }
}
