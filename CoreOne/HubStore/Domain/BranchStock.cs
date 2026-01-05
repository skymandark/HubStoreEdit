using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class BranchStock : BaseObject
    {
        [Display(Name = "الفرع")]
        [Required(ErrorMessage = "برجاء ادخال اسم الفرع بالعربية")]
        [Column(Order = 1)]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]

        public string NameArab { get; set; }

        [Display(Name = "الفرع بالانجليزية")]
        [Column(Order = 2)]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }
    }
}
