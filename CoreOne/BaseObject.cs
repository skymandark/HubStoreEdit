using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne
{
    public class BaseObject
    {
        [Key]
        [Column(Order = 0)]
        [Display(Name = "الكود")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BaseId { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        [Column(Order = 101)]
        public string Notes { get; set; }

        [Column(Order = 102)]
        public int? DocHeaderId { get; set; }


        [StringLength(1)]
        [Column(Order = 103)]
        public string ActionType { get; set; }

        [Column(Order = 104)]
        public DateTime? ActionDate { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        [Column(Order = 105)]
        public string UserDesc { get; set; }


        [Column(Order = 106)]
        public bool? Hide { get; set; }

        
    }
}
