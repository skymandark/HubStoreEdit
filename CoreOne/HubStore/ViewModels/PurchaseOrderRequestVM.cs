using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderRequestVM
    {
        public int RequestId { get; set; }
        public PurchaseOrderHeaderRequest PurchaseOrderHeaderRequest { get; set; }
        public List<PurchaseOrderDetailRequest> PurchaseOrderDetailRequests { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<ShipmentType> ShipmentTypeList { get; set; }
        public int WithoutCommits { get; set; }
        public int TempOrder { get; set; }
        public List<DirectTempDataVm> DirectTempDataList { get; set; }
        public List<DocDetailVm> Photos { get; set; } = new List<DocDetailVm>();
        public List<SectionType> SectionTypes { get; set; }
        public int SectionTypeId { get; set; }

    }

    public class SupplierTargetVm
    {
        public decimal? SupplierTarget { get; set; }
        public decimal? MyPurchases { get; set; }
        public decimal? SupplierTargetRest { get; set; }
    }

    public class PurchaseOrderHeaderRequest
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int SupplierId { get; set; }
        public string supplierName { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetAfterTax { get; set; }
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public int? ShipmentTypeId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }
        public int? CustomerId { get; set; }
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string SupplierDelegate { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal? NetValue { get; set; }
        public decimal TotalPrice { get; set; }
    }
    public class PurchaseOrderDetailRequest
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal Quantity { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }

        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal ValueAfterTaxes { get; set; }
        public decimal ValueAfterDeduction { get; set; }
        public decimal TotalPrice { get; set; }


        //Temp
        public int TempOrder { get; set; }

    }

    public class PurchaseOrderRequestReaultVM
    {
        public int RequestId { get; set; }
        public int SectionTypeId { get; set; }
        public PurchaseOrderHeaderRequestReault PurchaseOrderHeaderRequest { get; set; }
        public List<PurchaseOrderDetailRequestDto> PurchaseOrderDetailRequests { get; set; }
    }

    public class PurchaseOrderHeaderRequestReault
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int SupplierId { get; set; }
        public string Reference { get; set; }
        public string SupplierDelegate { get; set; }
        public long? InvoiceId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        
        public bool CreditPayment { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }
        public int? PaymentPeriodDays { get; set; }
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }

        public int? ShipmentTypeId { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }
        public int? CustomerId { get; set; }

       
        public bool? Closed { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        
        
        
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public int JournalIdOut { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }



    }
    public class PurchaseOrderDetailRequestReault
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
       

        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }

        public decimal TotalPrice { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }

        public int ItemPackageId { get; set; }



        //public bool IsNew { get; set; }
        //public bool IsZeroStock { get; set; }

    }

    public class PurchaseOrderDetailRequestDto
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public int ItemPackageId { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public int? InQuantity { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public int? InQuantityBonus { get; set; }
        public decimal TotalPrice { get; set; }

        //public bool IsNew { get; set; }
        //public bool IsZeroStock { get; set; }

        [Display(Name = "نواقص")]
        public bool IsDeficient { get; set; }
    }
}
