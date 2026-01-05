using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public class UserFlagDto
    {
        public string UserId { get; set; }
        public int FlagId { get; set; }
        public string FlagValue { get; set; }
    }
}
