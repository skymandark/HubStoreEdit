using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Repository.IdentityData
{
    public class UserIdentity:IdentityUser
    {
        public int UserSerial { get; set; }

        public int? EmployeeId { get; set; }

        [StringLength(50)]
        public string PinCode { get; set; }

        public bool IsAdmin { get; set; }
    }
}
