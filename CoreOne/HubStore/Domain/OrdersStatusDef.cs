using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class OrdersStatusDef :BaseObject
    {
        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string StateName { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string StateType { get; set; }
    }
}
