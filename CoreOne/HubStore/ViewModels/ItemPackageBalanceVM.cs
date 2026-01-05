using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemPackageBalanceVM
    {
        public int Balance { get; set; }
        public int ItemPackageId { get; set; }
        public string ItemPackageName { get; set; }
        public decimal Price { get; set; }

    }
}
