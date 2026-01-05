using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ClientBranch : BaseObject
    {
        public int ClientId { get; set; }
        public int BranchId { get; set; }

        [ForeignKey("ClientId")]
        public Client Client { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }
    }
}
