using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;

namespace HubStore.VM
{
    public class TransferOrderItemSheetVm
    {
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }
}