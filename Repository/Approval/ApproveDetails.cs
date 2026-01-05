using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class ApproveDetails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public int ApproveDefId { get; set; }
        public int ApproveStepId { get; set; }
        public int StatusId { get; set; }
        public int AppDetailOrder { get; set; }
        [Required]
        [StringLength(150)]
        public string UserId { get; set; }
        public DateTime ActionTme { get; set; }
        public int? ApproveStepStatusDefId { get; set; }


        [ForeignKey(nameof(ApproveDefId))]
        public ApproveSteps ApproveDef { get; set; }

        [ForeignKey(nameof(ApproveStepId))]
        public ApproveDefnetions ApproveStep { get; set; }

        [ForeignKey(nameof(ApproveStepStatusDefId))]
        public ApproveStepStatusDefs ApproveStepStatusDef { get; set; }

    }
}