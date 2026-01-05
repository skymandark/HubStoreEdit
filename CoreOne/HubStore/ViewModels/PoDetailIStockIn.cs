using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class PoDetailIStockIn
    {

        public int ReceiptId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal? PurchaseOrderQuantity { get; set; }
        public int Serial { get; set; }
        public int ItemPackageId { get; set; }
        public int StockInId { get; set; }
        public int? QuantityReceived { get; set; }
        public string RemarksArab { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public string BonusComment { get; set; }
        public int? BonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? BonusReceived { get; set; }
        public DateTime? BonusExpireDate { get; set; }

        public int?  ReturnQuantity { get; set; }
        public int? PreviousQuantity { get; set; }
        public string PackageName { get; set; }
        public int? RequestPendingQuantity { get; set; }
        public decimal? Price { get; set; }
        public string BatchNumber { get; set; } = "";
        public decimal ConsumerPrice { get; set; }

        public int  TotalQuantities { get; set; }
        public int PrevBonusQuantity { get; set; }

        public decimal? MainDiscountPercent { get; set; }

        public decimal? MainDiscountValue { get; set; }

        public decimal? AddedDiscountPercent { get; set; }

        public decimal? AddedDiscountValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public bool NoVat { get; set; }

        [Display(Name = "له تاريخ صلاحية ؟")]
        public bool IsExpired { get; set; }

        [Display(Name = "له رقم تشغيلة ؟")]
        public bool IsBatched { get; set; }
    }
}
