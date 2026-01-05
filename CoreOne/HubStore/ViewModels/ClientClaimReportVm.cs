using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientClaimReportVm
    {
        public int BaseId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public bool? IsClosed { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string SellOrderIdString { get; set; }
        public string SellEmployee { get; set; }


        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail
        public List<ClientClaimContent> ClientClaimContents { get; set; }
        public List<InvoiceClientClaimVm> InvoiceClientClaimVm { get; set; }
        public List<ReturnClientClaimVm> ReturnClientClaimVm { get; set; }

        public List<ClientClaimDetailDto> ClientClaimDetailList { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }


    public class ClientClaimDetailDto
    {
        public int ClientClaimId { get; set; }
        public int Serial { get; set; }
        public int? ContentTypeId { get; set; }
        public string ContentTypeName { get; set; }
        public int? DocId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientClaimDocTypeId { get; set; }
        public string ClientClaimDocTypeName { get; set; }
        public decimal? ContentValue { get; set; }
        public string Remarks { get; set; }
        public int? ItemsCount { get; set; }
        public decimal? ItemsValue { get; set; }
    }


    public class ClientClaimHeaderDto
    {
        public int BaseId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? ReturnTotal { get; set; }
        public decimal? DeductionTotal { get; set; }
        public decimal? TotalAfterDeduction { get; set; }
        public bool? IsClosed { get; set; }
    }
}
