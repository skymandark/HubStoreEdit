using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class FormsTemp : BaseObject
    {
        public int TransactionTypeId { get; set; }

        [ForeignKey("TransactionTypeId")]
        public TransactionType TransactionType { get; set; }

        public string UserId { get; set; }

        public string HeaderValue { get; set; }
        public string DetailValue { get; set; }

        public int DetailCount { get; set; }
    }
}
