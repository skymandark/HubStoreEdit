using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class PoDetailInvoice
    {
        public int PurchaseOrderId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal? PurchaseOrderQuantity { get; set; }
        public decimal? PurchaseOrderBonusQuantity { get; set; }
        public int? StockInQuantity { get; set; }
        public int? StockInBonusQuantity { get; set; }
        public int? ReturnQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public decimal? InvoiceQuantity { get; set; }
        public decimal? InvoicePrice { get; set; }
        public string PackageName { get; set; }
        public int ItemPackageId { get; set; }
        public decimal? Quantity { get; set; }  // For Return Quantity
        public int? RequestPendingQuantity { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string TransactionTypeName { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public bool NoVat { get; set; }
        public string BatchNumber { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public int TransactionDetailId { get; set; }
        public int TransactionId { get; set; }
        public int TransactionTypeId { get; set; }
        public int TransactionReceiptId { get; set; }
        public int? PoBonusQuantity { get; set; }
        //public string Notes { get; set; }
        //public int? DocHeaderId { get; set; }
        //public string ActionType { get; set; }
        //public DateTime? ActionDate { get; set; }
        //public string UserDesc { get; set; }
        //public bool? Hide { get; set; }


        public decimal PoDiscountValue { get; set; }
        public decimal PoAddedDiscountValue { get; set; }
        public decimal PoTotalValue { get; set; }
        public decimal PoVatValue { get; set; }
        public decimal PoNetValue { get; set; }
        public decimal PoTotalPrice { get; set; }


        public bool AddEditRow { get; set; }

    }
}
