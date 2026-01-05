using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public class UserInfoDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public int UserSerial { get; set; }
        public string PinCode { get; set; }
        public int? EmployeeId { get; set; }
        public bool IsAdmin { get; set; }
        public List<MenuDto> Menus { get; set; }
        public List<int> Flags { get; set; }
        public List<int> Apps { get; set; }
        public List<int> Branches { get; set; }
    }
}
