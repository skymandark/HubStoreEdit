using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class CriticalLog : BaseObject
    {
        [StringLength(50)]
        public string LogType { get; set; }
        [StringLength(100)]
        public string OperationName { get; set; }
        [StringLength(100)]
        public string TableName { get; set; }
        public string ExceptionMessage { get; set; }
        public string InnerExceptionMessage { get; set; }
    }
}
