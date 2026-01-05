using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class Menus
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MenuId { get; set; }
        [Required]
        [StringLength(50)]
        public string MenuName { get; set; }
        public int? MainMenu { get; set; }
        public int? Section { get; set; }
        public bool? Show { get; set; }
        public int? ApplicationId { get; set; }
        [StringLength(150)]
        public string Icon { get; set; }
        [StringLength(150)]
        public string HeaderName { get; set; }
        public bool IsFavorite { get; set; }
        public int MenuOrder { get; set; }
        [Required]
        [StringLength(250)]
        public string MenuUrl { get; set; }

        public bool IsMain { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Applications Application { get; set; }
    }
}