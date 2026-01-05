using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class ProfitabilityReportDto
    {


        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "من تاريخ")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إلي تاريخ")]
        public DateTime ToDate { get; set; }



        public int InvoiceTypeId { get; set; }
        public string InvoiceTypeName { get; set; }
        public string  DealingTypeName{ get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public int InvoiceNumber { get; set; }
        public int BranchClassficationId { get; set; }
        public int BranchId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required(ErrorMessage = "برجاء ادخال تاريخ المستند")]
        public DateTime InvoiceDate { get; set; }
        public string InvoiceWriter { get; set; }
        public decimal InvoiceTotalValue { get; set; }
        public decimal InvoiceTotalCost { get; set; }
        public decimal InvoiceProfit { get; set; }
        public decimal ReturnInvoiceTotalValue { get; set; }
        public decimal ReturnInvoiceTotalCost { get; set; }
        public decimal ReturnInvoiceTotalProfit { get; set; }
        public decimal NetProfit { get; set; }

        public List<BranchNames> Branches { get; set; }
        public List<InvoiceType> InvoiceTypeNames { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }

    }

    public class InvoiceType {
        public int InvoiceTypeId { get; set; }
        public string InvoiceTypeName { get; set; }
    }
}
