using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientInvoicesReportVm
    {
        public int? SellOrderId { get; set; }
        public int? InvoiceId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public string DistrictName { get; set; }
        public string ClientAddress { get; set; }
        public string DelegateName { get; set; }
        public int DelegateCode { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public DateTime DocDate { get; set; }
        public string SellEmployee { get; set; }
        public string ClaimDate { get; set; }
        public string Tafqeet { get; set; }


        public int ItemCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalVat { get; set; }
        public decimal NetValue { get; set; }


        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
        public string Message { get; set; }
        public string ForInquiry { get; set; }
        public string TaxLicenseMessage { get; set; }
        public string InvoiceMessage { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string ClientShipmentLine { get; set; }
        public string BranchPhone { get; set; }
        public string BranchLicense { get; set; }

        //Detail
        public List<ClientInvoiceDetailDto> ClientInvoiceDetailList { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }

    public class ClientInvoiceDetailDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string VendorName { get; set; }
        public int Quantity { get; set; }
        public int BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal PharmacyPrice { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class ClientInvoiceHeaderDto
    {
        public int BaseId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }
}
