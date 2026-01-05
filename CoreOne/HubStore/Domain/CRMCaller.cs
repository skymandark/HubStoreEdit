using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class CRMCaller : BaseObject
    {
        public string CallerId { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
