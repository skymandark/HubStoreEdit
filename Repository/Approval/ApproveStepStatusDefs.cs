using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval   
{
    public class ApproveStepStatusDefs
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public int ApproveStepfId { get; set; }
        [Required]
        [StringLength(100)]
        public string StatName { get; set; }
        public bool Approved { get; set; }
        public bool Binding { get; set; }
        public bool Reject { get; set; }
        public int Value { get; set; }


        [ForeignKey(nameof(ApproveStepfId))]
        public ApproveSteps ApproveSteps { get; set; }
    }
}