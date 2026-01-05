using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HubStore.VM
{
    public class ItemBalanceVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public decimal ActualBalance { get; set; } // الرصيد الفعلي (الحالي)
        public decimal AvailableBalance { get; set; } // الرصيد المتاح
        public decimal OpeningBalance { get; set; }
        public decimal TotalStockIn { get; set; }
        public decimal TotalStockOut { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}