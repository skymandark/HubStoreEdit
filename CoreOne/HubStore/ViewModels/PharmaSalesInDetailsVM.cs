using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
   public class PharmaSalesInDetailsVM
    {
        public int BaseId { get; set; }
        public DateTime EntryDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        public int? MainClientId { get; set; }
        public string MainClientName { get; set; }
        public int? SubClientId { get; set; }
        public int BranchId { get; set; }
        public int DefaultBranchId { get; set; }
        public string BranchName { get; set; }
        public string SubClientName { get; set; }

        public decimal? PaidPercent { get; set; }

        public decimal TotalValue { get; set; }

        public decimal Vat { get; set; }

        public decimal VatPercent { get; set; }

        public decimal DiscountPercent { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalCost { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string CardNumber { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string ClaimSheetNumber { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string ApprovalSheetNumber { get; set; }

        public decimal? CardDiscountPercent { get; set; }
        public SelectList CardDiscountPercentList { get; set; }

        public int? PaymentTypeId { get; set; }

        public int BranchShiftId { get; set; }

        public int? DeliveryId { get; set; }
        public int? DeliveryStatusId { get; set; }
        public string PaymentTypeName { get; set; }

        public decimal? PaidValue { get; set; }
        public decimal? PaidVisa { get; set; }

        public int? StatusId { get; set; }
        public bool NotAllowed { get; set; }

        public int? MainGroupId { get; set; }
        public string MainGroupName { get; set; }

        public string StatusName { get; set; }

        public bool? Delivery { get; set; }
        public bool? Deleted { get; set; }
        public bool? Void { get; set; }
        public string Notes { get; set; }

        public string ClientTypeName { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string EmployeeUserId { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string EmployeeUserName { get; set; }

        public DateTime? EmployeeActionDate { get; set; }

        [StringLength(1, ErrorMessage = "لا يمكن أن تتعدي 1 حرف")]
        public string EmployeeActionType { get; set; }



        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string SupervisorUserName { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string SupervisorUserId { get; set; }

        public DateTime? SupervisorActionDate { get; set; }

        [StringLength(1, ErrorMessage = "لا يمكن أن تتعدي 1 حرف")]
        public string SupervisorActionType { get; set; }


        [StringLength(1000, ErrorMessage = "لا يمكن أن تتعدي 1000 حرف")]
        public string HistoricalAction { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string SalesKey { get; set; }
        public string CashierName { get; set; }

        public decimal? PatientDiscountPercent { get; set; }
        public decimal? TotalMainClientValue { get; set; }
        public decimal? TotalSubClientValue { get; set; }
        public decimal? CardDiscountValue { get; set; }

        public int? VoidReasonId { get; set; }

        public int? ClientType { get; set; }
        public string DeliveryName { get; set; }
        public string InvoiceBarcode { get; set; }
        public string EmpName { get; set; }
        public decimal InsuranceClaimValue { get; set; } //قيمة المطالبة
        public decimal TotalValueBeforeCardDiscount { get; set; } //القيمة قبل الخصم علي ال item



        public List<Branch> BranchList { get; set; }

        //prop for VoidReason
        public bool HistoricalActionDecision { get; set; }
        public bool AddPrecedentDates { get; set; }
        public bool SalesAndCashier { get; set; }
        public bool IgnorePinCode { get; set; }
        public bool AddPromotionDiscount { get; set; }




        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
        public string LogoUrl { get; set; }

    }
}
