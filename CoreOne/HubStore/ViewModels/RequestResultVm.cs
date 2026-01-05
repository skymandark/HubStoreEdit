using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestResultVm
    {
        public int? RequestId { get; set; }
        public bool STATUS { get; set; }
        public string MESSAGE { get; set; }
        public string ERRORMESSAGE { get; set; }
        public int ApproveId { get; set; }
        //public int? JournalId { get; set; }
    }
}
