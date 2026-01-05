using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class Flag
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [MaxLength(100)]
        public string FlagName { get; set; }
        [MaxLength(100)]
        public string FlagText { get; set; }
        [MaxLength(100)]
        public string ControllerName { get; set; }
        [MaxLength(100)]
        public string ControllerText { get; set; }
        public bool IsMain { get; set; }
        public int? MainFlag { get; set; }
        public int Order { get; set; }
        public int ApplicationId { get; set; }
        public bool Show { get; set; }

        [MaxLength(50)]
        public string Icon { get; set; }

        [ForeignKey("ApplicationId")]
        public Applications Applications { get; set; }

    }
}