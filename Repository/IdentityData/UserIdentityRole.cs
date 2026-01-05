using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Repository.Approval;

namespace Repository.IdentityData
{
    public class UserIdentityRole: IdentityRole
    {
        public int? ApplicationId { get; set; }
        [StringLength(50)]
        public string RoleType { get; set; }
        public string RoleValue { get; set; }

        [ForeignKey("ApplicationId")]
        public Applications Applications { get; set; }
    }
}
