using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Http;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierClaimVm
    {
        public int BaseId { get; set; }
        public int RequestId { get; set; }
        [Required(ErrorMessage = "برجاء ادخال كود المورد")]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int SupplierClaimDocTypeId { get; set; }

        public decimal InvoiceTotal { get; set; }

        public decimal ReturnTotal { get; set; }
        public decimal ReturnStockTotal { get; set; }

        public decimal DeductionTotal { get; set; }

        public decimal TotalAfterDeduction { get; set; }
        public decimal GovernmentalTax { get; set; } //ضريبة الخصم والإضافة
        public decimal WithdrawTaxValue { get; set; } //ضريبة الخصم والإضافة

        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public string DocDate { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string Remarks { get; set; }

        public DateTime EntryDate { get; set; }

        public int? DocHeaderId { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }

        public IEnumerable<SupplierClaimDetail> SupplierClaimDetails { get; set; }
        public List<SupplierClaimContent> SupplierClaimContents { get; set; }
        public List<InvoiceSupplierClaimVm> InvoiceSupplierClaimVm { get; set; }
        public List<ReturnSupplierClaimVm> ReturnSupplierClaimVm { get; set; }
        public List<ReturnSupplierClaimVm> ReturnStockSupplierClaimVm { get; set; }
        public List<DocDetailVm> Photos { get; set; }
    }

    public class ClaimReturnInvoiceVm
    {
        public int PurchaseOrderId { get; set; }
        public string Reference { get; set; }
        public int DocId { get; set; }
        public int DocReceiptId { get; set; }
        public string DocName { get; set; }
        public int DocType { get; set; }
        public int ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public string Remarks { get; set; }

        public int PoReceiptId { get; set; }
    }

    public class InvoiceSupplierClaimVm
    {
        public int? InvoiceId { get; set; }
        public string Reference { get; set; }
        public int? ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public int? DocType { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public int PoReceiptId { get; set; }
        public int DocReceiptId { get; set; }
    }

    public class ReturnSupplierClaimVm
    {
        public int? ReturnId { get; set; }
        public string Reference { get; set; }
        public int? ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public int? DocType { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int PoReceiptId { get; set; }
        public int DocReceiptId { get; set; }
    }

    public class SupplierClaimHeaderType
    {
        public int SupplierId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public bool? IsClosed { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public decimal? ReturnStockTotal { get; set; }

        public int JournalIdOut { get; set; }


    }

    public class SupplierClaimDetailType
    {
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public int? DocId { get; set; }
        public decimal? ContentValue { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int? SupplierClaimDocTypeId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? ItemsCount { get; set; }
        public decimal? ItemsValue { get; set; }
    }

    public class SupplierClaimList
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public int SupplierId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public bool? IsClosed { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public decimal? ReturnStockTotal { get; set; }

    }

    public class SupplierClaimResultList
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
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool? Hide { get; set; }
        public decimal? ReturnStockTotal { get; set; }

        public decimal? DeductionTotal { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public bool? IsClosed { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public string SupplierName { get; set; }
    }

    public class SupplierClaimHeaderDto
    {
        public int BaseId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string Remarks { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal ReturnTotal { get; set; }
        public decimal ReturnStockTotal { get; set; }

        public decimal DeductionTotal { get; set; }
        public decimal TotalAfterDeduction { get; set; }
        public bool? IsClosed { get; set; }

        public decimal CashValue { get; set; }
        public decimal ChequeValue { get; set; }
        public int? DocHeaderId { get; set; }

    }

    public class SupplierClaimDetailDto
    {
        public int SupplierClaimId { get; set; }
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public string ContentTypeName { get; set; }
        public int? DocId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SupplierClaimDocTypeId { get; set; }
        public string SupplierClaimDocTypeName { get; set; }
        public decimal? ContentValue { get; set; }
        public string Remarks { get; set; }
        public int? ItemsCount { get; set; }
        public decimal? ItemsValue { get; set; }
        public int? DocHeaderId { get; set; }
    }

    public class SupplierClaimReport
    {
        public int BaseId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? ReturnStockTotal { get; set; }

        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public bool? IsClosed { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string PurchaseOrderIdString { get; set; }


        public string PurchaseEmployee { get; set; }


        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail
        public List<SupplierClaimContent> SupplierClaimContents { get; set; }
        public List<InvoiceSupplierClaimVm> InvoiceSupplierClaimVm { get; set; }
        public List<ReturnSupplierClaimVm> ReturnSupplierClaimVm { get; set; }
        public List<ReturnSupplierClaimVm> ReturnStockSupplierClaimVm { get; set; }

        public List<SupplierClaimDetailDto> SupplierClaimDetailList { get; set; }


        //Photos
        public List<DocDetailVm> Photos { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }

    }



    public class SupplierClaimDimmedVm
    {
        public int BaseId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string ReasonName { get; set; }
        public int ReasonId { get; set; }
        public int PoReceiptId { get; set; }

    }
}
