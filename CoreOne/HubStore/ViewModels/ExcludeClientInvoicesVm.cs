using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ExcludeClientInvoicesVm
    {

        public int BaseId { get; set; }
        public int ReceiptTypeId { get; set; }
        public int ReceiptId { get; set; }
        public int ClientInvoiceHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Value { get; set; }
        public decimal? VatValue { get; set; }
        public string Remarks { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string BatchNumber { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public int StockOutDetailId { get; set; }
        public int StockOutHeaderId { get; set; }

        public int BonusQuantity { get; set; }

        public bool Exclude { get; set; }

        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime InvoiceDate { get; set; }

    }
}
