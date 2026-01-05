using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class DeficiencyReportDto
    {
        public int BaseId { get; set; }
        public int BalanceQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public int BranchId { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public string PackageName { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public string SectionName { get; set; }
        public string BranchName { get; set; }

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyAddress { get; set; }


        [Display(Name = "حد الطلب")]
        public decimal? AskQuantity { get; set; }

        [Display(Name = "حد الأمان")]
        public decimal? SafeQuantity { get; set; }

        public List<VendorDto> vendors { get; set; }
        public int VendorId { get; set; }
        public int MaxType { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? FilterExpireDate { get; set; }

        public List<DeficiencyReportDetialsDto> DeficiencyReportDetialsList { get; set; }

    }

    public class DeficiencyReportDetialsDto
    {
        public int BaseId { get; set; }
        public int BalanceQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public int BranchId { get; set; }
        public int SubItemId { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public string PackageName { get; set; }
        public string ItemName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public int SectionId { get; set; }
        public int MainItemId { get; set; }
        public string SectionName { get; set; }
        public string BranchName { get; set; }

        [Display(Name = "حد الطلب")]
        public decimal? AskQuantity { get; set; }

        [Display(Name = "حد الأمان")]
        public decimal? SafeQuantity { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

    }

}
