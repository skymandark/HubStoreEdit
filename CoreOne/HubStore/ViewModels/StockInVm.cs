using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class StockInVm
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "الفرع")]
        public string BranchName { get; set; }

        [Display(Name = "الفرع")]
        public Branch Branch { get; set; }


        [Display(Name = "أمر الشراء")]
        public int PurchaseOrderId { get; set; }


        [Display(Name = "امر الشراء")]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }


        [Display(Name = "المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "المورد")]
        public string SupplierName { get; set; }


        [Display(Name = "المورد")]
        public Supplier Supplier { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }



        public IEnumerable<PoDetailForStockIn> StockInDetails { get; set; }
    }
    public class PoDetailForStockIn
    {

        public int BaseId { get; set; }


        public DateTime? EntryDate { get; set; }

        public DateTime DocDate { get; set; }


        public int BranchId { get; set; }


        public int? BranchStockId { get; set; }



        public string BranchName { get; set; }


        public string SupplierName { get; set; }



        public int? PurchaseOrderId { get; set; }

        public int OrderNo { get; set; }


        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        public int? InQuantity { get; set; }
        public int? InQuantityReceived { get; set; }



        public int StockInId { get; set; }



        public int? Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }




        public int PurchaseOrderQuantity { get; set; }



        public int? QuantityReceived { get; set; }



        public int? RejectedQuantity { get; set; }


        public string RejectComment { get; set; }



        public int? BonusQuantity { get; set; }

        public int? BonusReceived { get; set; }

        public string BonusComment { get; set; }



        public int? BadQuantity { get; set; }




        public int? ReturnQuantity { get; set; }



        public int? PreviousQuantity { get; set; }


        public string PackageName { get; set; }
        public int PackageId { get; set; }



        public string BadComment { get; set; }




        public DateTime? ExpireDate { get; set; }


        public DateTime? BonusExpireDate { get; set; }



        public string RemarksArab { get; set; }

        public string RemarksEng { get; set; }

        public int IdToCheck { get; set; }
    }

    public class StockInHeaderDto
    {
        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? PurchaseOrderReceiptId { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public int? DocHeaderId { get; set; }
        public List<string> Photos { get; set; }
    }

    public class StockInDetailDto
    {
        public int StockInId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public int? QuantityReceived { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }
        public string BonusComment { get; set; }

        public decimal ConsumerPrice { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }
        public string RemarksArab { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalValue { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalDiscountPercent { get; set; }
        public decimal TotalAddedDiscountPercent { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class StockInReport
    {
        public int BaseId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public string Notes { get; set; }

        public decimal? TotalValue { get; set; }
        public int ItemCount { get; set; }
        public string PurchaseEmployee { get; set; }
        public int ItemsReceivedCount { get; set; }
        public int BonusReceivedCount { get; set; }

        public decimal TotalQty { get; set; }

        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        // System Utility

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }

        //Detail
        public List<StockInDetailDto> StockInDetailList { get; set; }

        //ShowCompanyInfo
        public bool ShowCompanyInfo { get; set; }
    }
}
