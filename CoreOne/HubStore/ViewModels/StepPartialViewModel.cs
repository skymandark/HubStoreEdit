using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StepPartialViewModel
    {
        public long id { get; set; }
        public string action { get; set; }
        public string controller { get; set; }
        public string ApproveLink { get; set; }
        public int ApproveDefId { get; set; }
        public List<CoreOne.HubStore.ViewModels.RequestUserStepStatusesResultVm> Statuses { get; set; }
    }
}
