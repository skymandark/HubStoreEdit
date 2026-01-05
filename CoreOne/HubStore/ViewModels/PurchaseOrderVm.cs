using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderVm
    {
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }

        public int ReceiptTypeId { get; set; }
        public string ReceiptTypeName { get; set; }
        public int BaseIdForHeader { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required(ErrorMessage = "برجاء ادخال تاريخ المستند")]
        public DateTime DocDate { get; set; }

        public DateTime EntryDate { get; set; }

        [Required(ErrorMessage = "برجاء اختيار المورد")]
        public int? SupplierId { get; set; }

        public string SupplierName { get; set; }

        [Required(ErrorMessage = "برجاء ادخال رقم الأمر")]
        public string Reference { get; set; }

        public long? InvoiceId { get; set; }

        public string StatusName { get; set; }
        public int StatusId { get; set; }

        public decimal TotalValue { get; set; }

        public decimal VatValue { get; set; }
        public decimal VatPercent { get; set; }

        public bool CreditPayment { get; set; }

        public DateTime? DueDate { get; set; }

        public int? PaymentPeriodDays { get; set; }

        public string BranchName { get; set; }

        [Required(ErrorMessage = "برجاء تحديد الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        public string ShipmentTypeName { get; set; }
        [Required(ErrorMessage = "برجاء اختيار نوع الشحن")]
        public int? ShipmentTypeId { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "برجاء ادخال تاريخ التوصيل")]
        public DateTime DeliveryDate { get; set; }

        //public bool DirectShipping { get; set; }

        public string CustomerName { get; set; }

        public int? CustomerId { get; set; }

        public string Notes { get; set; }


        public decimal TotalQuantities { get; set; }

        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }

        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }


        public IEnumerable<Supplier> SupplierList { get; set; }
        public IList<Customer> CustomerList { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<BranchStock> BranchStockList { get; set; }
        public IEnumerable<Item> ItemList { get; set; }
        public IEnumerable<ShipmentType> ShipmentTypeList { get; set; }
        public IEnumerable<Status> StatusList { get; set; }
        public IEnumerable<Package> PackageList { get; set; }
        public List<PurchaseOrderDetail> PurchaseOrderDetailList { get; set; }



        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }
        public PurchaseOrderDetail PurchaseOrderDetail { get; set; }
        public Supplier Supplier { get; set; }
        public Customer Customer { get; set; }
        public List<string> PurchaseOrderList { get; set; }
        public List<string> ItemNameList { get; set; }



        public SelectList AllBranches { get; set; }
        public List<int> SelectedBranches { get; set; }
        public SelectList AllShipmentTypes { get; set; }
        public List<int> SelectedShipmentTypes { get; set; }

    }

    public class PurchaseOrderHeaderDto
    {

        public int ReceiptId { get; set; }
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }

        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        public string Reference { get; set; }
        public long? InvoiceId { get; set; }

        public int StatusId { get; set; }
        public string StatusName { get; set; }



        public bool CreditPayment { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? DueDate { get; set; }

        public int? PaymentPeriodDays { get; set; }

        public int BranchId { get; set; }
        public string BranchName { get; set; }
        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public int? ShipmentTypeId { get; set; }
        public string ShipmentTypeName { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DeliveryDate { get; set; }
        public decimal? VatPercent { get; set; }

        public bool? Closed { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }


        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class PurchaseOrderDetailDto
    {
        //Detail
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ItemQuantity { get; set; }
        public string PackageName { get; set; }
        public decimal ItemPrice { get; set; }
        public decimal ItemValue { get; set; }
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public int? BonusQuantity { get; set; }
        public decimal? ItemVatValue { get; set; }
        public decimal? ItemNetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        //public bool? IsNew { get; set; }
        //public bool? IsZeroStock { get; set; }

    }

    public class PurchaseOrderReport
    {
        //Header
        public int BaseId { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Reference { get; set; }
        public long? InvoiceId { get; set; }
        public string StatusName { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public string BranchName { get; set; }
        public string BranchStockName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string Remarks { get; set; }
        public string PurchaseEmployee { get; set; }
        public decimal? TotalDeduction { get; set; }
        public decimal? TotalNetValue { get; set; }
        public decimal? TotalAllValue { get; set; }
        public decimal? NetBeforeTax { get; set; }

        public int TotalQuantityWithoutBonus { get; set; }
        public int TotalQuantityWithBonus { get; set; }
        public int TotalBonusQuantity { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }

        //PurchaseOrder  
        public int POQuantitties { get; set; }
        public int PONQuantities { get; set; }
        public int POZQuantities { get; set; }
        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //DetailList
        public List<PurchaseOrderDetailDto> PurchaseOrderDetailList { get; set; }



        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }
    }
}
