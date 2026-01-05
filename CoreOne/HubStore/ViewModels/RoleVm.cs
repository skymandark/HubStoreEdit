using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public  class RoleVm
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string RoleType { get; set; }
        public string RoleValue { get; set; }
        public bool IsFound { get; set; }
    }
}
