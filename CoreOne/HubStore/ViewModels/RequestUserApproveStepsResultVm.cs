using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestUserApproveStepsResultVm
    {
        public int ApproveStepID { get; set; }
        public string ApproveName { get; set; }
        public int ApproveOrder { get; set; }
        public int ApproveCount { get; set; }
        public string ApproveLink { get; set; }
        public string Action { get; set; }
        public string Controller { get; set; }
        public int ApproveDefId { get; set; }
        public string ApproveDefName { get; set; }
    }
}
