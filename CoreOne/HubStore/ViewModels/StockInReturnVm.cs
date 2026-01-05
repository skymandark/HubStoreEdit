using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class StockInReturnVm
    {
        public int RequestId { get; set; }

        [Display(Name = "كود المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "المورد")]
        public string SupplierName { get; set; }

        public int StockInReturnHeaderId { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "الفرع")]
        public string BranchName { get; set; }

        [Display(Name = "المخزن")]
        public int? BranchStockId { get; set; }

        [Display(Name = "المخزن")]
        public string BranchStockName { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        public int IsDimmed { get; set; }
        public decimal TotalValue { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }


        public string ReasonName { get; set; }
        public bool? IsDeleted { get; set; }

        public bool? IsClosed { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }

        public List<Branch> BranchList { get; set; }
        public List<StockInDetailForStockInReturnVm> StockInReturnList { get; set; }
        public ReturnReason ReturnReason { get; set; }
        public List<ReturnReason> ReturnReasonsList { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
    }
    public class StockInReturnHeaderType
    {
        public int SupplierId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime DocDate { get; set; }
        public decimal TotalValue { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsClosed { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }

        public int JournalIdOut { get; set; }

    }

    public class StockInReturnHeaderVm
    {
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        public int BranchId { get; set; }

        public string BranchName { get; set; }

        public int? BranchStockId { get; set; }

        public string BranchStockName { get; set; }

        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        public decimal TotalValue { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? IsClosed { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        public int? DocHeaderId { get; set; }

        [StringLength(1)]
        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string UserDesc { get; set; }

        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }



        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

    }

    public class StockInReturnDetailType
    {
        public int? StockInHeaderId { get; set; }
        public int? PurchaseOrderHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int ItemPackageId { get; set; }
        public int? StockInQuantity { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; } = 0;
        public string BatchNumber { get; set; }
        public decimal ConsumerPrice { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
        public int? StockInQuantityBonus { get; set; }
        public int? BonusQuantity { get; set; }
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
    }

    public class StockInReturnDetailVm
    {

        public int BaseId { get; set; }
        [Display(Name = "كود")]
        public int StockInReturnHeaderId { get; set; }
        public int StockInReturnReceiptId { get; set; }

        public int? StockInHeaderId { get; set; }
        public int? StockInReceiptId { get; set; }

        public int ReasonId { get; set; }
        public int? PurchaseOrderHeaderId { get; set; }
        public int? PurchaseOrderReceiptId { get; set; }


        public int Serial { get; set; }

        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }

        public int? StockInQuantity { get; set; }

        public int? Quantity { get; set; }

        public decimal Price { get; set; } = 0;

        public string BatchNumber { get; set; }

        public decimal ConsumerPrice { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public decimal? Value { get; set; }

        public string Remarks { get; set; }

        public string Notes { get; set; }

        public int? DocHeaderId { get; set; }

        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string UserDesc { get; set; }

        public bool? Hide { get; set; }
        public int? StockInQuantityBonus { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
    }

    public class StockInReturnListType
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }
        public string UserId { get; set; }
        public int SupplierId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public decimal? TotalValue { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsClosed { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }

        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public string SupplierName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public int? ReturnReasonId { get; set; }

    }

    public class StockInDetailForStockInReturnVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int? Quantity { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public int? StockInHeaderId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? StockInQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public int? PreviousQuantityBonus { get; set; }
        public decimal? Value { get; set; }
        public int? StockInQuantityBonus { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public bool NoVat { get; set; }

        public int PoReceiptId { get; set; }
        public int ReceiptId { get; set; }


    }

    public class StockInReturnReport
    {
        public int BaseId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public decimal? TotalValue { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsClosed { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }

        public int PoItemCount { get; set; }
        public int SoItemCount { get; set; }
        public int ItemReturnCount { get; set; }
        public string PurchaseEmployee { get; set; }

        public int? ReturnReasonId { get; set; }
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

        public List<StockInReturnDetailVm> StockInReturnDetailList { get; set; }


        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }
}
