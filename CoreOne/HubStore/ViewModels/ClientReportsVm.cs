using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientReportsVm
    {

    }

    public class ClientDealingsVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime ToDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime? FromDate2 { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime? ToDate2 { get; set; }

        [Display(Name = "الصيدلية")]
        public int? ClientId { get; set; }

        [Display(Name = "نوع الصيدلية")]
        public int? ClientSubCategoryId { get; set; }

        [Display(Name = "نوع التقرير")]
        public int ReportType { get; set; }

        public List<ClientVm> PharmacyList { get; set; }
        public List<ClientSubCategory> ClientSubCategoryList { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }

    public class ClientDealingsDto
    {
        public int? ClientSubCategoryId { get; set; }
        public int? ClientId { get; set; }
        public int InvoiceId { get; set; }
        public string ClientName { get; set; }
        public DateTime DocDate { get; set; }
        public decimal InvoiceValue { get; set; }
        public decimal InvoiceCount { get; set; }
        public decimal AllInvoiceCountFirst { get; set; }
        public decimal AllInvoiceValueFirst { get; set; }
        public decimal AllInvoiceCountSecond { get; set; }
        public decimal AllInvoiceValueSecond { get; set; }
    }

    public class ProductivityVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime ToDate { get; set; }

        [Display(Name = "نوع التقرير")]
        public int ReportType { get; set; }

        [Display(Name = "نوع العميل")]
        public int? ClientCategoryId { get; set; }

        [Display(Name = "نوع الصيدلية")]
        public int? ClientSubCategoryId { get; set; }

        [Display(Name = "المنطقة")]
        public int? DistrictId { get; set; }

        public List<ClientCategory> ClientCategoryList { get; set; }
        public List<District> DistrictList { get; set; }
        public List<ClientSubCategory> ClientSubCategoryList { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }

    public class ProductivityDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int ClientCategoryId { get; set; }
        public int PharmaciesCount { get; set; }
        public int InvoicesCount { get; set; }
        public decimal SalesValue { get; set; }
        public decimal CompanySalesValue { get; set; }
        public decimal SalesPercent { get; set; }
    }
}
