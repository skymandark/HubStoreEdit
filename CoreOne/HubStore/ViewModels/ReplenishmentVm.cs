using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class ReplenishmentVm
    {
        public ReplenishmentHeaderVm ReplenishmentHeader { get; set; }
        public List<ReplenishmentDetailVm> ReplenishmentDetail { get; set; }
        public List<SupplierDto> SupplierList { get; set; }
        public List<SelectedItemsRep> SelectedItems { get; set; }
    }

    public class ReplenishmentHeaderVm
    {
        public int BaseId { get; set; }

        public DateTime ActionDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime AvgFromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime AvgToDate { get; set; }

        public int RepPeriod { get; set; }

        public bool IsDeficient { get; set; }
    }

    public class ReplenishmentDetailVm
    {
        public int ReplenishmentId { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public string ItemName { get; set; }
        [Display(Name = "اجمالي الكمية الخاصة بفترة التغطية")]
        public int TotalQuantity { get; set; }
        [Display(Name = "كمية المخزون")]
        public int BalanceQuantity { get; set; }
        [Display(Name = "كمية في الطريق")]
        public int NotReceivedQuantity { get; set; }
        public int RequestQuantity { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal ActualAverage { get; set; }
        public bool NoVat { get; set; }
        public decimal VatValue { get; set; }
        public bool IsDeficient { get; set; }

    }

    public class ReplenishmentDataVm
    {
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public string ItemName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal NotReceivedQuantity { get; set; }
        public decimal ActualAverage { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public bool NoVat { get; set; }
        public decimal VatValue { get; set; }
        public bool IsDeficient { get; set; }
    }

    public class SelectedItemsRep
    {
        public int ItemId { get; set; }
    }
    public class PurchaseOrderReplenishment
    {
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }
        public List<PurchaseOrderDetail> PurchaseOrderDetailList { get; set; }
    }

    public class ReplenishmentResult
    {
        public int ReplenishmentId { get; set; }
        public int PurchaseOrderId { get; set; }
        public decimal TotalValue { get; set; }
    }
}
