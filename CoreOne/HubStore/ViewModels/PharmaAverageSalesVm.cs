using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;
namespace CoreOne.HubStore.ViewModels
{
    public class PharmaAverageSalesVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public int P1Quantity { get; set; }
        public int P2Quantity { get; set; }
        public int P3Quantity { get; set; }
        public int SubCount { get; set; }
        public int SubSubCount { get; set; }
        public decimal PQuantity { get; set; }
        public decimal EstimateAverage { get; set; }
        public decimal ActualAverage { get; set; }
        public int SalesCount { get; set; }
    }

    public class SalesReportInDetailVm
    {
        public List<BranchNames> Branches { get; set; }
        public List<SectionDto> Sections { get; set; }
        public List<MainItemDto> MainItems { get; set; }
        public List<SubItemDto> SubItems { get; set; }
    }
   
}

