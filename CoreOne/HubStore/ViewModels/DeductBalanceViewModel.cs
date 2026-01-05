using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class DeductBalanceViewModel 
    {
        public int ItemPackageId { get; set; }
        public int LevelId { get; set; }
        public int PackageCount { get; set; }
        public int Balance { get; set; }
        public int BalanceBaseId { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }

    }
}
