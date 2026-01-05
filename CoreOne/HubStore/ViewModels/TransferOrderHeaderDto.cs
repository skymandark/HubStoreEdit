using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class TransferOrderHeaderDto
    {
        public int BaseId { get; set; }

        public int StockInHeaderId { get; set; }
        public int StockOutHeaderId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        [Column(TypeName = "DateTime")]
        public DateTime EntryDate { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string Reference { get; set; }


        public int FromBranchId { get; set; }

        public int ToBranchId { get; set; }

        public bool Closed { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public bool IsDeleted { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        public string Notes { get; set; }
        public string UserDesc { get; set; }
        public bool Hide { get; set; }

        public int? DocHeaderId { get; set; }

        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }


    }


}
