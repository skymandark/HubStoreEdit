using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestPurchaseOrderDetailResultVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public int PackageId { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
    }
}
