using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class StockInRequestVm
    {
        [Display(Name = "كود المرجعى")]
        public int BaseId { get; set; }

        [Display(Name = "كود ")]
        public int ReceiptId { get; set; }

        [Display(Name = "امر الشراء")]
        public int? PurchaseOrderId { get; set; }

        [Display(Name = "المورد")]
        public int? SupplierId { get; set; }

        [Display(Name = "المورد")]
        public string SupplierName { get; set; }

        [Display(Name = "المورد")]
        public Supplier Supplier { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Display(Name = "من أمر")]
        public int TransactionTypeId { get; set; }
        public List<TransactionType> TransactionTypeList { get; set; }

        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }

        public int IdToCheck { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public decimal TotalPrice { get; set; }

        public int DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }
        public int BranchStockId { get; set; }
        public bool InvoiceIssued { get; set; }
        public bool DirectSaveFlag { get; set; }

        public string BranchName { get; set; }
        public int ShipmentTypeId { get; set; }
        public string ShipmentTypeName { get; set; }

        public int BranchId { get; set; }
        public int ToBranchId { get; set; }

        public int? TransferOrderId { get; set; }

        public int RequestId { get; set; }

        public int AppSettingValue { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }

   
        public StockInHeaderRequestVm StockInHeaderRequestVm { get; set; }

        public List<StockInDetailsRequestVm> StockInDetailsRequestVm { get; set; }
        public List<StockInDetailsRequestDto> StockInDetailsRequestDto { get; set; }

        public List<StockInTransferDetails> transferOrderDetails { get; set; }

        public List<PoDetailIStockIn> PoStockIn { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<Branch> ToBranchList { get; set; }
        public IEnumerable<BranchStock> BranchStockList { get; set; }

        public bool IsPoOrder { get; set; }
        public bool IsTransferApprove { get; set; }
        public int? StockOutHeaderId { get; set; }

    }

    public class StockInResultVm
    {
        public int? BaseId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public bool IsPoOrder { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string ToBranchName { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public int IdToCheck { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public List<PoDetailIStockIn> PoStockIns { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int? StockOutHeaderId { get; set; }
        public int TransferOrderId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? TransferReceiptId { get; set; }
    }

    public class StockInHeaderRequestVm
    {
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SupplierId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int JournalIdOut { get; set; }
        public int? TransferOrderId { get; set; }
        public int TransactionTypeId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public string Notes { get; set; }
        public int DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }

    public class StockInDetailsRequestVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }

        public int PurchaseOrderQuantity { get; set; }
        public int? QuantityReceived { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }
        public string BonusComment { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public decimal Price { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int ItemPackageId { get; set; }

    }
    public class StockInDetailsRequestNewDto
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? QuantityReceived { get; set; }
        public int PurchaseOrderQuantity { get; set; }

        public int StockOutOrderQty { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? BonusReceived { get; set; }

        public int? PurchaseOrderId { get; set; }
        public int ReturnQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public string BatchNumber { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int TransferOrderId { get; set; }

        public int StockOutHeaderId { get; set; }

        public int Quantity { get; set; }
    }
    public class StockInDetailsRequestDto
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int? QuantityReceived { get; set; }
        public int PurchaseOrderQuantity { get; set; }

        public int StockOutOrderQty { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? BonusReceived { get; set; }

        public int? PurchaseOrderId { get; set; }
        public int ReturnQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public string BatchNumber { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int TransferOrderId { get; set; }

        public int StockOutHeaderId { get; set; }

        public int Quantity { get; set; }
    }

    public class StockInResultListVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public bool? IsDeleted { get; set; }
        public int? BranchStockId { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string SupplierName { get; set; }
        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public int TransferOrderId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public  bool IsPoOrder { get; set; }
        public int ReceiptId { get; set; }
        public int? POReceiptId { get; set; }
        public  int? StockOutReceiptId { get; set; }
        public int? TransferReceiptId { get; set; }
        public int? FromBranchId { get; set; }
        public string FromBranchName { get; set; }

    }

    public class StockInTransferHeaders
    {
        public int BaseId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int Quantity { get; set; }
        public string Notes { get; set; }
        public int TransferOrderId { get; set; }
        public int TransferReceiptId { get; set; }
        public int StockReceiptId { get; set; }


        public int TransferBaseId { get; set; }
        public int StockBaseId { get; set; }

    }

    public class StockInTransferDetails
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int TransferOrderId { get; set; }
        public int StockOutHeaderId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int Quantity { get; set; }
        public int InQuantity { get; set; }
        public decimal ConsumerPrice { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? TransferReceiptId { get; set; }
        public int StockOutReceiptId { get; set; }

        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal NetValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal CostPrice { get; set; }

    }
}
