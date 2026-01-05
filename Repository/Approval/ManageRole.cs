using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval   
{
    public class ManageRole
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [MaxLength(150)]
        public string RoleId { get; set; }
        [MaxLength(50)]
        public string RoleType { get; set; }
        public string RoleValue { get; set; }

        public int ApplicationId { get; set; }

        [ForeignKey("ApplicationId")]
        public Applications Applications { get; set; }
    }
}
