using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class ApprovesUsers
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public int ApproveStepId { get; set; }

        [Required]
        [StringLength(150)]
        public string UserId { get; set; }

        [ForeignKey(nameof(ApproveStepId))]
        public ApproveSteps ApproveStep { get; set; }
    }
}