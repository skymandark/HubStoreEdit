using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class UserValidations
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [StringLength(150)]
        public string UserId { get; set; }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ValidId { get; set; }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ValidValue { get; set; }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ApplicationId { get; set; }

        public int? AccountManagerBranch { get; set; }
        public int? CustomerAccountManager { get; set; }

        [StringLength(150)]
        public string ApplicationUserId { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Applications Application { get; set; }

        [ForeignKey(nameof(ValidId))]
        public ValidDefs Valid { get; set; }
    }
}