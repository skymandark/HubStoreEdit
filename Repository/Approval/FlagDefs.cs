using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class FlagDefs
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [MaxLength(100)]
        public string FlagType { get; set; }

        public int ApplicationId { get; set; }

        [MaxLength(250)]
        public string FlagDesc { get; set; }


        [ForeignKey("ApplicationId")]
        public Applications Applications { get; set; }
    }
}
