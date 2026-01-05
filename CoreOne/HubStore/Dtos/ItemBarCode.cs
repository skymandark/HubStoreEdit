using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Dtos
{
    public class ItemBarCodeDto
    {
        public int StockInId { get; set; }
        public int? ItemId { get; set; }
        public string ItemName { get; set; }
        public List<ItemBarCode> Data { get; set; }
    }

    public class ItemBarCodeData
    {
        public int PurchaseOrderId { get; set; }
        public int StockInId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CompanyName { get; set; }
        public string BatchNumber { get; set; }
        public string BarCode { get; set; }
    }

    public class ItemBarCode
    {
        public string BarCode { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public string CompanyName { get; set; }

    }

    public class ItemBarCodeComponent
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ItemQuantity { get; set; }
        public string ExpireDateMonth { get; set; }
        public string ExpireDateYear { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string ExpireDate { get; set; }
        public string BatchNumber { get; set; }
    }
}
