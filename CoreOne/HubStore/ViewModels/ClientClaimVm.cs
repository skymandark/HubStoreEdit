using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientClaimVm
    {
        public int BaseId { get; set; }
        public int RequestId { get; set; }

        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public int? SellOrderId { get; set; }

        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public string DocDate { get; set; }

        public DateTime EntryDate { get; set; }

        public decimal? InvoiceTotal { get; set; }

        public decimal? ReturnTotal { get; set; }

        public decimal? DeductionTotal { get; set; }

        public decimal? TotalAfterDeduction { get; set; }

        public string Remarks { get; set; }

        public bool? IsClosed { get; set; }


        public decimal CashValue { get; set; }

        public decimal ChequeValue { get; set; }

        public List<ClientClaimDetailVm> ClientClaimDetailList { get; set; }
        public List<TransactionType> TransactionTypes { get; set; }
        public List<ClientClaimContent> ClientClaimContents { get; set; }

        public List<InvoiceClientClaimVm> InvoiceClientClaimVm { get; set; }
        public List<ReturnClientClaimVm> ReturnClientClaimVm { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }

    }

    public class ClientClaimHeaderType
    {
        public int? ClientId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public string Remarks { get; set; }
        public bool? IsClosed { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal CashValue { get; set; }
        public decimal ChequeValue { get; set; }
        public int JournalIdOut { get; set; }

    }

    public class ClientClaimHeaderVm
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public string Remarks { get; set; }
        public bool? IsClosed { get; set; }
        public decimal CashValue { get; set; }
        public decimal ChequeValue { get; set; }
    }

    public class ClientClaimDetailType
    {
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public int? TransactionTypeId { get; set; }
        public int? DocId { get; set; }
        public int? SellOrderId { get; set; }
        public decimal? ContentValue { get; set; }
        public int? ItemsCount { get; set; }
        public decimal? ItemsValue { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }

    public class ClientClaimDetailVm
    {
        public int ClientClaimId { get; set; }
        public string ClientClaimName { get; set; }
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public string ContentTypeName { get; set; }
        public int? TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }
        public int? DocId { get; set; }
        public int? SellOrderId { get; set; }
        public decimal? ContentValue { get; set; }
        public int? ItemsCount { get; set; }
        public decimal? ItemsValue { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }

    public class ClientClaimIndexList
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserDesc { get; set; }

        public string UserId { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public string Remarks { get; set; }
        public bool? IsClosed { get; set; }

    }




    public class ClaimReturnInvoiceDto
    {
        public int SellOrderId { get; set; }
        public string Reference { get; set; }
        public int DocId { get; set; }
        public string DocName { get; set; }
        public int DocType { get; set; }
        public int ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public string Remarks { get; set; }
        public int SellOrderReceiptId { get; set; }
        public int DocReceiptId { get; set; }
    }

    public class InvoiceClientClaimVm
    {
        public int? InvoiceId { get; set; }
        public string Reference { get; set; }
        public int? ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public int? DocType { get; set; }
        public int? SellOrderId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int SellOrderReceiptId { get; set; }
        public int ReceiptDocId { get; set; }
    }

    public class ReturnClientClaimVm
    {
        public int? ReturnId { get; set; }
        public string Reference { get; set; }
        public int? ItemCount { get; set; }
        public decimal? TotalValue { get; set; }
        public int? DocType { get; set; }
        public int? SellOrderId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int SellOrderReceiptId { get; set; }
        public int ReceiptDocId { get; set; }
    }
}
