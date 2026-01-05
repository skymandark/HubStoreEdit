using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Dtos
{
    public class FormsTempDto
    {
        public int BaseId { get; set; }
        public string HeaderValue { get; set; }
        public string DetailValue { get; set; }
        public string TransactionTypeId { get; set; }
        public string UserId { get; set; }
    }
}
