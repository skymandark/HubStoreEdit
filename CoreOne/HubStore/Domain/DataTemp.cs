using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class DataTemp : BaseObject
    {
        public int TransactionTypeId { get; set; }
        [StringLength(50)]
        public string UserId { get; set; }
        public bool IsHeader { get; set; }
        public int TempOrder { get; set; }
        public string TempContent { get; set; }


        [ForeignKey(nameof(TransactionTypeId))]
        public TransactionType TransactionType { get; set; }

    }
}
