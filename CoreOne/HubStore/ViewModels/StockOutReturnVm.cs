using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class StockOutReturnVm
    {
        public int BaseId { get; set; }
        public int RequestId { get; set; }
        public int TransactionTypeId { get; set; }

        public string TransactionTypeName { get; set; }

        public int OrderId { get; set; }

        [Display(Name = "كود العميل")]
        public int ClientId { get; set; }

        [Display(Name = "العميل")]
        public string ClientName { get; set; }


        [Display(Name = "كود الفرع")]
        public int BranchId { get; set; }


        [Display(Name = "الفرع")]
        public string BranchName { get; set; }


        [Display(Name = "كود المخزن")]
        public int? BranchStockId { get; set; }

        [Display(Name = "مخزن")]
        public string BranchStockName { get; set; }


        [Display(Name = "تاريخ الادخال")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        public bool? IsDeleted { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public List<StockOutReturnDetailVm> StockOutReturnDetailList { get; set; }
        public List<Branch> BranchList { get; set; }
        public List<TransactionType> TransactionTypeList { get; set; }
    }

    public class StockOutReturnDetailVm
    {
        public int StockOutReceiptId { get; set; }
        [Display(Name = "كود")]
        public int StockOutReturnHeaderId { get; set; }

        [Display(Name = "مسلسل")]
        public int Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        public bool NoVat { get; set; }

        [Display(Name = "الصنف")]
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }


        [Display(Name = "كود الوحده")]
        public int ItemPackageId { get; set; }

        [Display(Name = "الوحده")]
        public string PackageName { get; set; }

        [Display(Name = "كمية الامر")]
        public int? Quantity { get; set; }

        [Display(Name = "السعر")]
        public decimal Price { get; set; }

        [Display(Name = "القيمة")]
        public decimal? Value { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }

        public DateTime? ExpireDate { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutQuantity { get; set; }
        public int? BonusQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal CostPrice { get; set; }
    }

    public class StockOutReturnHeaderTypeVm
    {
        public int TransactionTypeId { get; set; }
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal TotalValue { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public int JournalIdOut { get; set; }


    }

    public class StockOutReturnDetailTypeVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int ItemPackageId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
        public decimal Price { get; set; }
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutQuantity { get; set; }
        public int BonusQuantity { get; set; }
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
        public decimal CostPrice { get; set; }

    }

    public class StockOutReturnTypeList
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public int TransactionTypeId { get; set; }
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? TotalValue { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutQuantity { get; set; }
    }

    public class StockOutReturnIndexList
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }
        public string UserId { get; set; }
        public int TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? TotalValue { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public string ClientName { get; set; }
        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public int SellOrderReceiptId { get; set; }

    }


    public class StockOutDetailDto
    {
        public int StockOutReturnHeaderId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal? SellOrderQuantity { get; set; }
        public int? StockOutQuantity { get; set; }
        public int? ReturnQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public decimal? InvoiceQuantity { get; set; }
        public decimal Price { get; set; }
        public string PackageName { get; set; }
        public int ItemPackageId { get; set; }
        public decimal VatValue { get; set; }
        public decimal Value { get; set; }
        public decimal? Quantity { get; set; }
        public int? RequestPendingQuantity { get; set; }
        public int? StockOutHeaderId { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public bool NoVat { get; set; }


    }


    //Request With Names
    public class StockOutReturnHeaderRequest
    {
        public int TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal TotalValue { get; set; }
        public string Notes { get; set; }
        public string UserDesc { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class StockOutReturnDetailRequest
    {
        public int StockOutReturnHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutQuantity { get; set; }

    }
}
