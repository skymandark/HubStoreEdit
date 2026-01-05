using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SellOrderReturnReportVm
    {
        public int BaseId { get; set; }
        public int SellOrderId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }

        public int SoItemCount { get; set; }
        public int ItemReturnCount { get; set; }
        public decimal? TotalValue { get; set; }
        public string SellEmployee { get; set; }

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

        public List<SoReturnDetailDto> SoReturnDetailList { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }

    public class SoReturnHeaderDto
    {
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
    }
    public class SoReturnDetailDto
    {
        public int SoReturnId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string Remarks { get; set; }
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
