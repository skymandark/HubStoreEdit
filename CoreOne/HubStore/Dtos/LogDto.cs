using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Dtos
{
    public class LogDto
    {
        public int BaseId { get; set; }
        public string TableName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string UserName { get; set; }
        public string MachineName { get; set; }
        public string IpAddress { get; set; }
        public DateTime ActionDate { get; set; }
    }

    public class LogDataDto
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
