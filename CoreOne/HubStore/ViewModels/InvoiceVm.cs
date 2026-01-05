using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class InvoiceVm
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "امر الشراء")]
        public int? PurchaseOrderId { get; set; }

        [Display(Name = "المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "المورد")]
        public string SupplierName { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }

        public int IdToCheck { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }
        public int? DueDaysNumber { get; set; }
        public int IsDimmed { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        //public List<int> StockIds { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ReceiveDate { get; set; }

        public int RequestId { get; set; }

        public bool? Claimed { get; set; }

        public string BranchName { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public int BranchId { get; set; }
        //public Supplier Supplier { get; set; }
        //public PurchaseOrderHeader PurchaseOrderHeader { get; set; }

        public int? DocHeaderId { get; set; }

        public int SupplierInvoiceId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }

        public List<SupplierInvoiceDetailDto> PoInvoices { get; set; }
        public InvoiceVm SupplierInvoiceHeader { get; set; }
        public List<DocDetailVm> Photos { get; set; }
        public List<SupplierInvoiceDetailDto> SupplierInvoiceDetail { get; set; }
    }

    public class InvoiceResultVm
    {
        public int BaseId { get; set; }
        public int POReceiptId { get; set; }

        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public int IdToCheck { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public List<PoDetailInvoice> PoInvoices { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public bool? Claimed { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public int BranchId { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class InvoiceResultListVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public string Reference { get; set; }
        public string Remarks { get; set; }
        public string SupplierName { get; set; }
        public bool? Claimed { get; set; }
        public int PoReceiptId { get; set; }

    }

    public class SupplierInvoiceHeaderVm
    {
        public int? PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public string Reference { get; set; }
        public string Remarks { get; set; }
        public bool? Claimed { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public int BranchId { get; set; }
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ReceiveDate { get; set; }

     
    }

    public class SupplierInvoiceDetailVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int ItemPackageId { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
        public string Remarks { get; set; }
        public decimal? Value { get; set; }


        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalPrice { get; set; }
        public string BatchNumber { get; set; }
        public int BonusQuantity { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public int TransactionDetailId { get; set; }
        public int TransactionId { get; set; }
        public int TransactionTypeId { get; set; }
    }

    public class SupplierInvoiceHeaderDto
    {
        public int BaseId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? PurchaseOrderReceiptId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        public bool? IsDeleted { get; set; }
        public bool? Claimed { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }

    }
    public class SupplierInvoiceDetailDto
    {
        public int BaseId { get; set; }
        public int InvoiceHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Value { get; set; }
        public string Remarks { get; set; }
        public int TransactionReceiptId { get; set; }
        public int ReceiptId { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal ConsumerPrice { get; set; }

        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionId { get; set; }
        public int TransactionDetailId { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string BatchNumber { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public int TransactionQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public int PendingQuantity { get; set; }
        public int PreviousBonusQuantity { get; set; }
        public int PendingBonusQuantity { get; set; }
        public int BonusQuantity { get; set; }
        public int TransactionBonusQuantity { get; set; }
        public bool? NoVat { get; set; }


        public decimal PoAddedDiscountValue { get; set; }
        public decimal PoAddedDiscountPercent { get; set; }
        public decimal PoDiscountPercent { get; set; }
        public decimal PoDiscountValue { get; set; }
        public decimal PoNetValue { get; set; }
        public decimal PoTotalValue { get; set; }
        public decimal PoVatValue { get; set; }
        public decimal PoTotalPrice { get; set; }
        public decimal PoQuantity { get; set; }
        public decimal PoBonusQuantity { get; set; }



    }
    public class SupplierInvoiceReport
    {
        //Header
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string BranchName { get; set; }
        public decimal? TotalValue { get; set; }
        public int ItemCount { get; set; }
        public string PurchaseEmployee { get; set; }
        public bool? Claimed { get; set; }

        public double? PrevBalance { get; set; }
        public double? CurrentBalance { get; set; }
        public double? PaidBalance { get; set; }


        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail
        public List<SupplierInvoiceDetailDto> SupplierInvoiceDetailList { get; set; }

        //Photos
        public List<DocDetailVm> Photos { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }

    public class StockInPoReturn
    {
        public int POReceiptId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionId { get; set; }
        public decimal TotalValue { get; set; }
        public int TransactionReceiptId { get; set; }
    }

    public class StockInPoReturnRequest
    {
        public int PurchaseOrderId { get; set; }
        public int TransactionTypeId { get; set; }
        public int TransactionId { get; set; }
        public int TransactionDetailId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public int BonusQuantity { get; set; }
        public int TransactionReceiptId { get; set; }
    }
}
