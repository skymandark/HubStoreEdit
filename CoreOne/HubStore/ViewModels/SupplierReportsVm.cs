using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierReportsVm
    {

    }

    public class PurchasesInvoicedReport
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime ToDate { get; set; }

        [Display(Name = "المخزن")]
        public int? BranchId { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
        public List<BranchNames> Branches { get; set; }
        public List<SectionDto> Sections { get; set; }
        public List<MainItemDto> MainItems { get; set; }
        public List<SubItemDto> SubItems { get; set; }
        public List<SupplierDto> Suppliers { get; set; }
    }
    public class PurchasesInvoicedReportDto
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public int InvoiceId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public bool? Claimed { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalPrice { get; set; }
       public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }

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
        public string ItemNameEng { get; set; }
        public string SalesMan { get; set; }

    }


    public class ChangeInPriceVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime ToDate { get; set; }

        [Display(Name = "نسبة التغيير")]
        public decimal? Percent { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }

    }

    public class ChangeInPriceDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal LastPrice { get; set; }
        public decimal PreviousLastPrice { get; set; }
        public decimal ChangeInPrice { get; set; }
        public decimal ChangeInPricePercent { get; set; }
        public string SupplierName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }

        public string SectionTypeName { get; set; }
    }
}
