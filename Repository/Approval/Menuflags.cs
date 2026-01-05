using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class MenuFlags
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int FlagId { get; set; }
        [Required]
        [StringLength(100)]
        public string FlagName { get; set; }
        public int MenuId { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int AppId { get; set; }

        [ForeignKey(nameof(MenuId))]
        public Menus Menu { get; set; }

        [ForeignKey(nameof(AppId))]
        public Applications Application { get; set; }
    }
}