using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StockCostReportDto
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal ItemCost { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal ExpectedDiscount { get; set; }
        public decimal TotalConsumerPrice { get; set; }
        public decimal TotalNetValue { get; set; }

        public List<StockCostReportDto> DetailList { get; set; }
    }
}
