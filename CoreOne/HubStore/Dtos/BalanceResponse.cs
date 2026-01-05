using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public  class BalanceResponse
    {
        public bool Success { get; set; }
        public BalanceDto Data { get; set; }
        public decimal CostValue { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class BalanceDto
    {
        public int ItemId { get; set; }
        public int BranchId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal TotalStockIn { get; set; }
        public decimal TotalStockOut { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal AverageCost { get; set; }
        public DateTime LastUpdated { get; set; }
        public int CostValue { get; set; }
    }
}
