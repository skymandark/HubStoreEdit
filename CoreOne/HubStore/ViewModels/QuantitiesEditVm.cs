using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class QuantitiesEditVm
    {
        public int RequestId { get; set; }
        public List<TransferOrderDetailsDto> Details { get; set; }
        public List<QuantitiesEditItem> Quantities { get; set; }
    }

    public class QuantitiesEditItem
    {
        public int ItemId { get; set; }
        public decimal NewQuantity { get; set; }
    }
}
