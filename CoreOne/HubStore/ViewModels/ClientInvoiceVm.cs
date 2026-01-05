using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientInvoiceVm
    {
        public int RequestId { get; set; }
        public int BaseId { get; set; }

        [Display(Name = "امر الشراء")]
        public int? SellOrderId { get; set; }

        public int? TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; }

        [Display(Name = "العميل")]
        public int? ClientId { get; set; }
        public string ClientName { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }


        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }


        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public bool? IsDeleted { get; set; }

        public List<TransactionType> TransactionTypeList { get; set; }

        public List<ClientInvoiceDetailVm> ClientInvoiceDetail { get; set; }

        public int BranchId { get; set; }

        public List<BranchVM> BranchList { get; set; }


    }

    public class ClientInvoiceHeaderType
    {
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string Reference { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal VatValue { get; set; }
        public DateTime? EntryDate { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public int JournalIdOut { get; set; }
        public int BranchId { get; set; }
        public bool InvIsBonus { get; set; }

    }

    public class ClientInvoiceHeaderVm
    {
        public int SellOrderId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal VatValue { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Remarks { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public int BranchId { get; set; }
    }



    public class ClientInvoiceDetailType
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int ItemPackageId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Value { get; set; }
        public decimal VatValue { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public string BatchNumber { get; set; }
        public int BonusQuantity { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public decimal NetValue { get; set; }
        public int? StockOutDetailId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public bool? Exclude { get; set; }


    }
    public class ClientInvoiceDetailVm
    {
        public int StockOutReceiptId { get; set; }
        public int ClientInvoiceHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public decimal? Value { get; set; }
        public decimal VatValue { get; set; }
        public string Remarks { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalValue { get; set; }
        public string BatchNumber { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public int BonusQuantity { get; set; }

        public bool IsReviewed { get; set; }

        public int SellOrderId { get; set; }
        public int StockOutQuantity { get; set; }
        public int StockOutBonusQuantity { get; set; }
        public int StockOutHeaderId { get; set; }
        public int StockOutDetailId { get; set; }
        public int PreviousQuantity { get; set; }
        public int PendingQuantity { get; set; }
        public int PreviousBonusQuantity { get; set; }
        public int PendingBonusQuantity { get; set; }

        public bool? NoVat { get; set; }





        public decimal SoAddedDiscountValue { get; set; }
        public decimal SoAddedDiscountPercent { get; set; }
        public decimal SoDiscountPercent { get; set; }
        public decimal SoDiscountValue { get; set; }
        public decimal SoNetValue { get; set; }
        public decimal SoTotalValue { get; set; }
        public decimal SoVatValue { get; set; }
        public decimal SoTotalPrice { get; set; }
        public decimal SoQuantity { get; set; }
    }

    public class ClientInvoiceListIndex
    {
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public string Reference { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal VatValue { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Remarks { get; set; }
        public bool? IsDeleted { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public string UserDesc { get; set; }
        public int SellOrderReceiptId { get; set; }
    }

    public class SoDetailInvoice
    {
        public int SellOrderId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal? SellOrderQuantity { get; set; }
        public int? StockOutQuantity { get; set; }
        public int? ReturnQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public decimal? InvoiceQuantity { get; set; }
        public decimal? InvoicePrice { get; set; }
        public string PackageName { get; set; }
        public int PackageId { get; set; }
        public decimal? VatValue { get; set; }
        public int? RequestPendingQuantity { get; set; }

    }

    public class StockOutForInvoice
    {
        public int SellOrderId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int? StockOutDetailId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public int BonusQuantity { get; set; }
    }
}
