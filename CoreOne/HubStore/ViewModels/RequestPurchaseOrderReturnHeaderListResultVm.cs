using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestPurchaseOrderReturnHeaderListResultVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public string Notes { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public string Reference { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public string SupplierName { get; set; }
        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public bool? Claimed { get; set; }


    }
}
