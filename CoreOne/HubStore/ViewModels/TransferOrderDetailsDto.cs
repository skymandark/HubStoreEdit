using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class TransferOrderDetailsDto
    {
        public int BaseId { get; set; }
        public int Serial { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OutQuantity { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ItemCostPrice { get; set; }

        public int TransferOrderId { get; set; }
        public int ItemId { get; set; }
        public int TempOrder { get; set; }

        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int BalanceCounter { get; set; }

        public int? TransferReceiptId { get; set; }
        public bool AllBalancesOnlyOne { get; set; }

        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal NetValue { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public bool? NoVat { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public int? ReceiptId { get; set; }
        public int BranchId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public int? BonusQuantity { get; set; }


    }
}
