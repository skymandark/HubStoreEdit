using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StagnantItemsReportVm
    {
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }

        public int SectionId { get; set; }
        public string SectionName { get; set; }

        public int SubItemId { get; set; }
        public string SubItemName { get; set; }

        public int VendorId { get; set; }
        public string VendorName { get; set; }

        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        public int? BranchId { get; set; }
        public string BranchName { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? LastItemTransactionDate { get; set; }


        [Display(Name = "من : ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [Display(Name = "إلى : ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        // Lists
        public List<MainItemDto> MainItems { get; set; }
        public List<SectionDto> Sections { get; set; }
        public List<SubItemDto> SubItems { get; set; }
        public List<VendorDto> Vendors { get; set; }
    }

    public class StagnanetItemVm
    {
        public int ItemId { get; set; }
        public DateTime LastTransDate { get; set; }
        public int LastBranchId { get; set; }
        public string LastBranchName { get; set; }
        public DateTime? TransActionDate { get; set; }
    }
}
