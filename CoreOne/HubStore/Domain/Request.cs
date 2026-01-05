using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Request:BaseObject
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public string RequestContent { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }

        [ForeignKey("RequestDefId")]
        public RequestDef RequestDef { get; set; }

        [ForeignKey("MasterRequestId")]
        public Request BaseRequest { get; set; }
    }
}
