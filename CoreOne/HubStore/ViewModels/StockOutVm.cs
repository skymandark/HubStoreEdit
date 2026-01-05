using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StockOutVm
    {
        public int ReceiptId { get; set; }
        public int BaseId { get; set; }

        public int RequestId { get; set; }

        [Display(Name = "امر البيع")]
        public int SellOrderId { get; set; }

        [Display(Name = "كود الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "الفرع")]
        public string BranchName { get; set; }

        [Display(Name = "كود العميل")]
        public int? ClientId { get; set; }

        [Display(Name = "العميل")]
        public string ClientName { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Display(Name = "من أمر")]
        public int? TransactionTypeId { get; set; }

        public string TransactionTypeName { get; set; }


        [Display(Name = "إلي فرع")]
        public int? ToBranch { get; set; }

        public string ToBranchName { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }
        public string Notes { get; set; }

        [Display(Name = "مخزن")]
        public string BranchStockName { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }

        public bool IsRevised { get; set; }
        public List<StockOutDetailVm> StockOutDetail { get; set; }
        public List<Branch> BranchList { get; set; }
        public List<TransactionType> TransactionTypeList { get; set; }
        public List<TransferOrderDetailsDto> transferOrderDetails { get; set; }

        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public bool DirectSaveflag { get; set; }  // for direct SellOrder or Not
        public int TransferOrderId { get; set; }

        public bool IsSellOrder { get; set; }
        public bool IsTransferApprove { get; set; }
        public bool IsPharmacyWritten { get; set; }


    }

    public class StockOutHeaderVm
    {
        public int BaseId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public int SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }
        public int? ToBranch { get; set; }
        public int? TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransferOrderId { get; set; }
        public bool IsPharmacyWritten { get; set; }

    }

    public class StockOutDetailVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }

        public int? ReceiptId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public int? BonusQuantity { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public int? SellOrderId { get; set; }
        public int SellOrderQuantity { get; set; }
        public int BonusReceived { get; set; }
        public int ReturnQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal CostPrice { get; set; }
        public int? TransferOrderId { get; set; }
        public decimal? OutQuantity { get; set; }
        public decimal? InQuantity { get; set; }


    }
    public class StockOutDetailNewVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int PackageId { get; set; }

        public int? ReceiptId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public int? BonusQuantity { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public int? SellOrderId { get; set; }
        public int SellOrderQuantity { get; set; }
        public int BonusReceived { get; set; }
        public int ReturnQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal CostPrice { get; set; }
        public int? TransferOrderId { get; set; }
        public decimal? OutQuantity { get; set; }
        public decimal? InQuantity { get; set; }


    }
    public class StockOutDetailForStockOutReturnVm
    {
        public int StockOutReceiptId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public decimal BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public string BatchNumber { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal ConsumerPrice { get; set; }
        public bool NoVat { get; set; }
        public decimal CostPrice { get; set; }

    }
    public class StockOutHeaderType
    {
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int? ToBranch { get; set; }
        public int? TransactionTypeId { get; set; }
        public bool IsRevised { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public int JournalIdOut { get; set; }
        public int? TransferOrderId { get; set; }
        public bool IsReviewed { get; set; }
        public bool IsPharmacyWritten { get; set; }
    }
    public class StockOutHeaderTypeNew
    {
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        
        public int? ToBranch { get; set; }
        public int? TransactionTypeId { get; set; }
        public bool IsRevised { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }

        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        
        
       
        public int JournalIdOut { get; set; }
        public int? TransferOrderId { get; set; }
        public bool IsReviewed { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }
    public class StockOutDetailType
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public int Quantity { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal CostPrice { get; set; }
        public decimal Price { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }

    }
    public class StockOutDetailTypeNew
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        
        public int Quantity { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal CostPrice { get; set; }
        public decimal Price { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int PackageId { get; set; }
    }

    public class StockOutListIndex
    {
        public int? SellOrderReceiptId { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public int? ToBranch { get; set; }
        public int? TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        //public string Reference { get; set; }
        public string Remarks { get; set; }
        public int TransferOrderId { get; set; }
        public bool IsSellOrder { get; set; }
        public int? TransferReceiptId { get; set; }
        public bool IsPharmacyWritten { get; set; }
    }


    public class StockOutCompare
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal CompareQuantity { get; set; }
        public string InternalBarCode { get; set; }
        public string ExternalBarCode { get; set; }
        public string BatchNumber { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public int PackageId { get; set; }
        public int? BonusQuantity { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal CostPrice { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public int ReviewedQuantity { get; set; }
        public int StockOutHeaderId { get; set; }

    }


}
