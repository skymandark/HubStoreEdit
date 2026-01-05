using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class Log : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string TableName { get; set; }

        public string OldValue { get; set; }

        public string NewValue { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string UserName { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string MachineName { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string IpAddress { get; set; }

        public int? ReferenceId { get; set; }
    }
}
