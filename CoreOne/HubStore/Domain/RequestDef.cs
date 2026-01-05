using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class RequestDef:BaseObject
    {
        [Display(Name = "نوع الطلب")]
        [Required(ErrorMessage = "برجاء ادخال نوع الطلب بالعربية")]
        [Column(Order = 1)]
        public string RequestName_Arab { get; set; }

        [Display(Name = "نوع الطلب بالانجليزية")]
        [Column(Order = 2)]
        public string RequestName_Eng { get; set; }

        public bool IsHeader { get; set; }

        public string TableName { get; set; }

        public string TypeName { get; set; }

        public string DetailIds { get; set; }

        public ICollection<Request> Requests { get; set; }

        public int ApproveDefinitionId { get; set; }
    }
}
