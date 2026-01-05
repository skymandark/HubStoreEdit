using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class ApproveSteps
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public int ApproveDefId { get; set; }
        [Required]
        [StringLength(100)]
        public string ApproveName { get; set; }
        [Required]
        [StringLength(100)]
        public string MenueName { get; set; }
        public int ApproveOrder { get; set; }
        public int? MenuId { get; set; }
        [Required]
        [StringLength(100)]
        public string ApprovsSysName { get; set; }
        public int ApproveCount { get; set; }
        public bool? Deleted { get; set; }
        [StringLength(100)]
        public string ApproveLink { get; set; }
        [StringLength(100)]
        public string Action { get; set; }
        [StringLength(100)]
        public string Controller { get; set; }
        public bool LastProgramaticStep { get; set; }


        [ForeignKey(nameof(ApproveDefId))]
        public ApproveDefnetions ApproveDef { get; set; }
    }
}