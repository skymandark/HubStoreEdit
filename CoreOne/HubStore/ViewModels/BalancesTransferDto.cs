using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Principal;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class BalancesTransferDto
    {
        public List<ApproveDefDto> ApproveDefs { get; set; }

        [Required(ErrorMessage = "من فضلك اختر نوع الحركة")]
        [Display(Name = "نوع الحركة")]
        public int ApproveDefId { get; set; }
        public List<BalanceDetailDto> BalanceDetailList { get; set; }
    }
    public class BalanceHeaderDto
    {
        public int BaseId { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int BranchId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalMainDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public string RemarksArab { get; set; }
        public int ApproveDefId { get; set; }
        public string ApproveDefName { get; set; }
        public string BranchName { get; set; }
    }

    public class BalanceDetailDto
    {
        public int BaseId { get; set; }
        public int HeaderId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? TotalValue { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? AddedDiscount { get; set; }
        public decimal? MainDiscount { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal Price { get; set; }
        public int ItemId { get; set; }

    }
    public class BalanceTransferRequest
    {

        public int TICKETIDOUT { get; set; }
        public int JOURNALIDOUT { get; set; }
        public DateTime TICKETDATEOUT { get; set; }
        public string ErrorMsg { get; set; }
        public int ApproveDefnetionId { get; set; }
        public int HeaderId { get; set; }

    }

    public class ApproveDefDto {
        public int Id { get; set; }
        public string ApprovName { get; set; }
       
    }
}
