using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SellOrderReportVm
    {
        //Header
        public int BaseId { get; set; }
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public string StatusName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal NetAfterTax { get; set; }
        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string Remarks { get; set; }
        public string PurchaseEmployee { get; set; }

        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //DetailList
        public List<SellOrderDetailReportVm> SellOrderDetailList { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }

    public class SellOrderReportIndexVm
    {
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public string BranchName { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public int StatusId { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal NetAfterTax { get; set; }
        public bool CreditPayment { get; set; }
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int? BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? ShipmentTypeId { get; set; }
        public DateTime DeliveryDate { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public string StatusName { get; set; }
        public string BranchStockName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string OrderStatusName { get; set; }
        public int OrdersStatusDefId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }

    }

    public class SellOrderDetailReportVm
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal TotalPrice { get; set; }


    }

}
