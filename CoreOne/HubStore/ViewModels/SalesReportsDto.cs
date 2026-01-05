using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class SalesReportsDto
    {
    }
    public class SalesPositionVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }
        public int ReportType { get; set; }
        public string ReportName { get; set; }
        public decimal NetValue { get; set; }
        public int SalesCount { get; set; }
        public decimal SalesPercent { get; set; }
        public decimal Profit { get; set; }
        public string Branches { get; set; }
        public string ReportTypeName { get; set; }
        public int ItemId { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public string ItemName { get; set; }
        public int MainClientId { get; set; }
        public string SectionName { get; set; }
    }

    public class AverageSalesVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public string SectionName { get; set; }
        public int SectionId { get; set; }
        public string MainItemName { get; set; }
        public int MainItemId { get; set; }
        public string SubItemName { get; set; }
        public int SubItemId { get; set; }
        public int? Quantity { get; set; }
        public decimal EstimateAverage { get; set; }
        public decimal ActualAverage { get; set; }
        public int SalesCount { get; set; }

        [Display(Name = "تحت التصريف")]
        public bool IsUnderSelling { get; set; }


        [Display(Name = "لا يتم الترحيل للمخزن")]
        public bool IsNoStock { get; set; }


        [Display(Name = "جدول")]
        public bool IsUnTradable { get; set; }


        [Display(Name = "نواقص")]
        public bool IsDeficient { get; set; }


        [Display(Name = "ثلاجة")]
        public bool IsFridge { get; set; }


        [Display(Name = "POS")]
        public bool IsPos { get; set; }

        [Display(Name = "Online")]
        public bool IsOnline { get; set; }

        [Display(Name = "يصرف بنظام النقاط")]
        public bool IsPoints { get; set; }

        [Display(Name = "يصرف هدايا")]
        public bool IsGifts { get; set; }

        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }

        [Display(Name = "له تاريخ صلاحية ؟")]
        public bool IsExpired { get; set; }
    }
    public class AverageSalesDto
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        public List<SectionDto> Sections { get; set; }
        public List<MainItemDto> MainItems { get; set; }
        public List<SubItemDto> SubItems { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }
    public class SalesReportInDetail
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime BranchShiftStartDate { get; set; }
        public DateTime BranchShiftEndDate { get; set; }
        public int InvoiceId { get; set; }
        public int SubClientId { get; set; }
        public string SubClientName { get; set; }
        public int MainClientId { get; set; }
        public string MainClientName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal Discounts { get; set; }
        public decimal InsuranceClaimValue { get; set; }
        public decimal TotalValueBeforeCardDiscount { get; set; } // صافي الفاتورة بعد الخصومات
        public decimal CardDiscountPercent { get; set; }
        public decimal PatientDiscountPercent { get; set; }
        public int MoneyPointId { get; set; }
        public string MoneyPointName { get; set; }
        public int BranchShiftId { get; set; }
        public string BranchShiftName { get; set; }

        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }

        public decimal ReturnNetValue { get; set; }
        public decimal ReturnTotalValue { get; set; }

        public decimal NetValueAfterReturn { get; set; }



        [Display(Name = "تحت التصريف")]
        public bool IsUnderSelling { get; set; }


        [Display(Name = "لا يتم الترحيل للمخزن")]
        public bool IsNoStock { get; set; }


        [Display(Name = "جدول")]
        public bool IsUnTradable { get; set; }


        [Display(Name = "نواقص")]
        public bool IsDeficient { get; set; }


        [Display(Name = "ثلاجة")]
        public bool IsFridge { get; set; }


        [Display(Name = "POS")]
        public bool IsPos { get; set; }

        [Display(Name = "Online")]
        public bool IsOnline { get; set; }

        [Display(Name = "يصرف بنظام النقاط")]
        public bool IsPoints { get; set; }

        [Display(Name = "يصرف هدايا")]
        public bool IsGifts { get; set; }

        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }

        [Display(Name = "له تاريخ صلاحية ؟")]
        public bool IsExpired { get; set; }

        public int ItemId { get; set; }

        public string ItemName { get; set; }
        public string SalesMan { get; set; }

    }
}
