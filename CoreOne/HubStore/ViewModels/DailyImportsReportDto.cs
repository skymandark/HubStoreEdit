using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class DailyImportsReportDto
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "تاريخ اليوم")]
        public DateTime TodayDate { get; set; }
        public int ItemId { get; set; }
        public int ImportedQty { get; set; }

        public string ItemName { get; set; }
        public string BranchName { get; set; }

        public int MainItemId { get; set; }
        public List<MainItemDto> MainItems { get; set; }

        public int SectionId { get; set; }
        public List<SectionDto> Sections { get; set; }

        public int SubItemId { get; set; }
        public List<SubItemDto> SubItems { get; set; }

        public int BranchId { get; set; }
        public List<BranchNames> Branches { get; set; }

        public int VendorId { get; set; }
        public List<VendorDto> Vendors { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }
    }
}
