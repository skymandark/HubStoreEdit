using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderReturnRequestVM
    {
        public int BaseId { get; set; }
        public int PurchaseOrderReturnId { get; set; }
        public int IsDimmed { get; set; }
        public int RequestId { get; set; }
        public PurchaseOrderReturnHeaderRequest PurchaseOrderReturnHeaderRequest { get; set; }
        public List<PurchaseOrderReturnDetailRequest> PurchaseOrderReturnDetailRequests { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<BranchStock> BranchStockList { get; set; }



        [Display(Name = "امر الشراء")]
        public int PurchaseOrderId { get; set; }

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

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }
        public List<ReturnReason> ReturnReasonsList { get; set; }
        public ReturnReason ReturnReason { get; set; }

        public string ReasonName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }

    }

    public class PurchaseOrderReturnHeaderRequest
    {
        public int PurchaseOrderId { get; set; }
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
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }

        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }
        public decimal TotalPrice { get; set; }

    }

    public class PurchaseOrderReturnDetailRequest
    {
        public int PurchaseOrderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string Notes { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalPrice { get; set; }

        public decimal InvoicePrice { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
        public int? DocHeaderId { get; set; }

    }

    public class PurchaseOrderReturnRequestReaultVM
    {
        public int RequestId { get; set; }
        public PurchaseOrderReturnHeaderRequestReault PurchaseOrderReturnHeaderRequestReault { get; set; }
        public List<PurchaseOrderReturnDetailRequestReault> PurchaseOrderReturnDetailRequestReaults { get; set; }
    }

    public class PurchaseOrderReturnHeaderRequestReault
    {
        public string Notes { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? Claimed { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public int? ReturnReasonId { get; set; }
        public decimal TotalPrice { get; set; }

        public int JournalIdOut { get; set; }


    }

    public class PurchaseOrderReturnDetailRequestReault
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }


        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int BonusQuantity { get; set; }

    }

    public class PoReturnHeaderDto
    {
        public int BaseId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? Claimed { get; set; }
        public int? ReturnReasonId { get; set; }


    }

    public class PoReturnDetailDto
    {
        public int PoReturnId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Value { get; set; }
        public string Remarks { get; set; }
    }

    public class PoReturnReport
    {
        public int BaseId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }

        public int PoItemCount { get; set; }
        public int ItemReturnCount { get; set; }
        public decimal? TotalValue { get; set; }
        public string PurchaseEmployee { get; set; }
        public int? ReturnReasonId { get; set; }



        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail

        public List<PoReturnDetailDto> PoReturnDetailList { get; set; }
    }

}
