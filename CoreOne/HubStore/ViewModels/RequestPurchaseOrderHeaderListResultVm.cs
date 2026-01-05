using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestPurchaseOrderHeaderListResultVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int SupplierId { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal NetAfterTax { get; set; }
        public bool CreditPayment { get; set; }
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int BranchId { get; set; }
        public int? ShipmentTypeId { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? CustomerId { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public int? BranchStockId { get; set; }
        public string SupplierName { get; set; }
        public string BranchName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public string UserDesc { get; set; }
        public int BranchClassificationId { get; set; }

    }
}
