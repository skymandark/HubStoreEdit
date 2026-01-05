using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval   
{
    public class UserFlags
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [StringLength(150)]
        public string UserId { get; set; }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int FlagId { get; set; }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [StringLength(250)]
        public string FlagValue { get; set; }

        [ForeignKey(nameof(FlagId))]
        public MenuFlags MenuFlags { get; set; }
    }
}