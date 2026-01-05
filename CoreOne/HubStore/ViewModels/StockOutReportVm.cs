using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StockOutReportVm
    {
        public int BaseId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? SellOrderId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }

        public decimal? TotalValue { get; set; }
        public int ItemCount { get; set; }
        public string SellEmployee { get; set; }
        public int ItemsReceivedCount { get; set; }
        public int BonusReceivedCount { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }

        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail
        public List<StockOutDetailReportDto> StockOutDetailReportDto { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }

    public class SoDetailForStockOut
    {
        public int BaseId { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime DocDate { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchName { get; set; }
        public string ClientName { get; set; }
        public int ClientOrderId { get; set; }
        public int OrderNo { get; set; }
        public string ItemName { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityReceived { get; set; }
        public int StockOutId { get; set; }
        public int? Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }
        public int SellOrderQuantity { get; set; }
        public int? QuantityReceived { get; set; }
        public int? RejectedQuantity { get; set; }
        public string RejectComment { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }
        public string BonusComment { get; set; }
        public int? BadQuantity { get; set; }
        public int? ReturnQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public string PackageName { get; set; }
        public int PackageId { get; set; }
        public string BadComment { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public int IdToCheck { get; set; }
    }

    public class StockOutHeaderDto
    {
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public int SellOrderReceiptId { get; set; }
        public int TransferOrderReceiptId { get; set; }
        public int ReceiptId { get; set; }
    }

    public class StockOutDetailReportDto
    {
        public int StockInId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal CostPrice { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        //   public int? QuantityReceived { get; set; }
        public int? BonusQuantity { get; set; }
        // public int? BonusReceived { get; set; }
        //  public string BonusComment { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }

        public string BatchNumber { get; set; }

        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public decimal TotalDiscountPercent { get; set; }
        public decimal TotalAddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

    }
}
