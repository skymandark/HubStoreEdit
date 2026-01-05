using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PosStockIn : BaseObject
    {
        public int StockInHeaderId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }

        public int? SectionTypeId { get; set; }

        public decimal TransValue { get; set; }

        public int BranchId { get; set; }

        public int FromBranchId { get; set; }

        public int? JournalId { get; set; }
        public DateTime? JournalEntryDate { get; set; }

        //Relations
        [ForeignKey(nameof(BranchId))]
        public Branch Branch { get; set; }

        [ForeignKey(nameof(FromBranchId))]
        public Branch FromBranch { get; set; }

        [ForeignKey(nameof(SectionTypeId))]
        public SectionType SectionType { get; set; }



    }
}
