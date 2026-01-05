using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class BranchTypeVM
    {
        public int BaseId { get; set; }

        public string Name_Arab { get; set; }

        public string Name_Eng { get; set; }

        public string Notes { get; set; }

        public int? DocHeaderId { get; set; }

        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        public string UserDesc { get; set; }

        public bool? Hide { get; set; }
    }
}
