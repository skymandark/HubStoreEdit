using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class RequestTransferOrderHeaderDto
    {
        public int BaseId { get; set; }
        public int TransferReceiptId { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string Reference { get; set; }
        public int StockInHeaderId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int? FromBranchId { get; set; }
        public int? ToBranchId { get; set; }
        public int? ShipmentTypeId { get; set; }
        public bool Closed { get; set; }
        public string FromBranchName { get; set; }
        public string ToBranchName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy,mm,dd}")]
        public DateTime? ActionDate { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public string Notes { get; set; }
        public int TransferOrderStatusId { get; set; }
        //public bool IsPharmacyWritten { get; set; }

    }

    public class ItemTransferOrderVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public string ActiveIngredientName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public string VendorName { get; set; }
        public int? StockAccount { get; set; }
        public string MedicineFormName { get; set; }
        public string SellMainPackageName { get; set; }
        public string SellSubPackageName { get; set; }
        public int BuyMainPackageId { get; set; }
        public string BuyMainPackageName { get; set; }
        public string BuySubPackageName { get; set; }
        public string BuyTradeTypeName { get; set; }
        public string SellTradeTypeName { get; set; }
        public string ScientificGroupName { get; set; }
        public string Notes { get; set; }
        public int? Quantity { get; set; }
        public decimal AddedDiscount { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal MainDiscount { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal? ItemValue { get; set; }
        public bool IsDeficient { get; set; }
        public int? QuotaQuantity { get; set; }
        public bool IsAdmin { get; set; }
        public bool? NoVat { get; set; } = false;
        public decimal QuantityOnWay { get; set; }
        public decimal ItemCostPrice { get; set; }
        public int BonusQuantity { get; set; }
        public decimal ConsumerPrice { get; set; }

        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }

        [Display(Name = "تاريخ بداية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferStartDate { get; set; }

        [Display(Name = "تاريخ نهاية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndDate { get; set; }

        [Display(Name = "العرض ينتهى فى ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndedDate { get; set; }

    }
    public class TransferOrderHeaderTypeVm
    {
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string Reference { get; set; }
        public int FromBranchId { get; set; }
        public int ToBranchId { get; set; }
       
        public bool Closed { get; set; }
        public string Remarks { get; set; }
        public bool IsDeleted { get; set; }
        public int ShipmentTypeId { get; set; }
        public int TransferOrderStatusId { get; set; }
        
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }
        
        //public bool IsPharmacyWritten { get; set; }
    }

    //public class TransferOrderHeaderTypeVm
    //{
    //    [DataType(DataType.Date)]
    //    [Column(TypeName = "Date")]
    //    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
    //    public DateTime DocDate { get; set; }
    //    public DateTime EntryDate { get; set; }
    //    public int FromBranchId { get; set; }
    //    public int ToBranchId { get; set; }
    //    public string Reference { get; set; }
    //    public bool Closed { get; set; }
    //    public string Remarks { get; set; }
    //    public bool IsDeleted { get; set; }
    //    public string Notes { get; set; }
    //    public int? DocHeaderId { get; set; }
    //    public string ActionType { get; set; }
    //    public DateTime? ActionDate { get; set; }
    //    public string UserDesc { get; set; }
    //    public bool Hide { get; set; }
    //    public int ShipmentTypeId { get; set; }
    //    public int TransferOrderStatusId { get; set; }
    //    //public bool IsPharmacyWritten { get; set; }
    //}
    public class TransferOrderHeaderVm
    {
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }
        public int ReceiptTypeId { get; set; }
        public string ReceiptTypeName { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int FromBranchId { get; set; }
        public string FromBranchName { get; set; }
        public int ToBranchId { get; set; }
        public string ToBranchName { get; set; }
        public string Reference { get; set; }
        public bool Closed { get; set; }
        public string Remarks { get; set; }
        public bool IsDeleted { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }
        public int ShipmentTypeId { get; set; }
        public string ShipmentTypeName { get; set; }
        public int TransferOrderStatusId { get; set; }
        public string TransferOrderStatusName { get; set; }
        //public bool IsPharmacyWritten { get; set; }
    }


    public class TransferOrderRequestDto
    {
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }

        public int RequestId { get; set; }
        public int ToBranch { get; set; }
        public int FromBranch { get; set; }
        public int ShipmentTypeId { get; set; }
        public int TempOrder { get; set; }

        public bool IsApprovalRequest { get; set; }

        //Dtos
        public RequestTransferOrderHeaderDto RequestTransferOrderHeaderDto { get; set; }
        public TransferOrderHeaderTypeVm TransferOrderHeaderTypeVm { get; set; }

        //Lists
        public List<ShipmentType> ShipmentTypes { get; set; }
        public List<Branch> ToBranches { get; set; }
        public List<Branch> FromBranches { get; set; }
        public List<TransferOrderDetailsDto> TransferOrderDetails { get; set; }
        public List<TransferOrderDetailsTypeVm> TransferOrderDetailsTypes { get; set; }

    }

    public class TransferOrderListTypeVm
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }
        public int StockInHeaderId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int FromBranchId { get; set; }
        public int ToBranchId { get; set; }
        public string Reference { get; set; }
        public bool Closed { get; set; }
        public string Remarks { get; set; }
        public bool IsDeleted { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public int ShipmentTypeId { get; set; }
        public bool IsPharmacyWritten { get; set; }
        public string FromBranchName { get; set; }
        public string ToBranchName { get; set; }
        public string StatusName { get; set; }
        public string StepName { get; set; }
    }


    public class TransferOrderDetailsTypeVm
    {
        public int Serial { get; set; }
        public decimal Quantity { get; set; }
        public decimal InQuantity { get; set; }
        public decimal OutQuantity { get; set; }
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int ItemId { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }
    }

    public class TransferOrderDetailsVm
    {
        public int BaseId { get; set; }
        public int TransferOrderId { get; set; }

        public int Serial { get; set; }

        public decimal Quantity { get; set; }

        public decimal InQuantity { get; set; }

        public decimal OutQuantity { get; set; }

        public string RemarksArab { get; set; }

        public string RemarksEng { get; set; }

        public decimal Price { get; set; }

        public decimal CostPrice { get; set; }

        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal TotalValue { get; set; }
    }
    public class TransferOrderReportVm
    {
        public TransferOrderHeaderVm TransferOrderHeader { get; set; }
        public List<TransferOrderDetailsVm> TransferOrderDetails { get; set; }

        // System Utility
        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
        public string SellEmployee { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }
}
