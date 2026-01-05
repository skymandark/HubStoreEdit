using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Approval
{
    public class Notification
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Id { get; set; }

        [Required]
        [StringLength(150)]
        public string UserId { get; set; }

        [Required]
        public string Url { get; set; }

        [Required]
        public string Text { get; set; }

        public bool Seen { get; set; }

        public DateTime Time { get; set; }
    }
}
