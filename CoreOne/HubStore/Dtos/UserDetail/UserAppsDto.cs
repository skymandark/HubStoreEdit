using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public class UserAppsDto
    {
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationText { get; set; }
        public string ApplicationUrl { get; set; }
    }
}
