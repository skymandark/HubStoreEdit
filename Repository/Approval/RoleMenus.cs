using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class RoleMenus
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [StringLength(150)]
        public string RoleId { get; set; }
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MenuId { get; set; }

        [ForeignKey(nameof(MenuId))]
        public Menus Menu { get; set; }
    }
}