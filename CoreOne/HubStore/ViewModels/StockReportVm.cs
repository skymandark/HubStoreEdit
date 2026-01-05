using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class StockReportVm
    {
        public Branch Branch { get; set; }
        public int BranchId { get; set; }
        public List<StockReportBranchesVm> BranchesList { get; set; }
    }

    public class StockReportBranchesVm
    {

        public int BaseId { get; set; }
        public string BranchName { get; set; }


    }

    public class ItemOpenBalanceStockReport
    {
        public int Serial { get; set; }
        public Branch Branch { get; set; }
        public int OpenQuantity { get; set; }
        public int BalanceQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public int PackageId { get; set; }
        public Package Package { get; set; }
        public DateTime StockDate { get; set; }
        public int BranchId { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public string PackageName { get; set; }
        public string BranchName { get; set; }
        public int SectionId { get; set; }
        public decimal CostValue { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public bool WatchCostPrice { get; set; }

        public int ItemPackageId { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public List<VendorDto>  vendors{ get; set; }
        public decimal StockAccount { get; set; }
    }

    public class StockReportDetail
    {
        public int BaseId { get; set; }

        public int SerialId { get; set; }
        public Branch Branch { get; set; }
        public int OpenQuantity { get; set; }
        public int BalanceQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public int PackageId { get; set; }
        public Package Package { get; set; }
        public DateTime StockDate { get; set; }
        public int BranchId { get; set; }
        public DateTime ExpireDate { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public string PackageName { get; set; }
        public string BranchName { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        // System Utility
        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        public List<StockReportDetail> DetailList { get; set; }

    }

    public class PrintStockReportVm
    {
        public List<ItemOpenBalanceStockReport> DetailedList { get; set; }
        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
    }
}
