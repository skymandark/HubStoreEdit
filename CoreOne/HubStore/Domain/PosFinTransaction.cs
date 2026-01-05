using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class PosFinTransaction : BaseObject
    {
        public int ShiftId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ShiftDate { get; set; }

        public int PosTransTypeId { get; set; }
        public int? SectionId { get; set; }
        public decimal TransValue { get; set; }
        public int? ClientId { get; set; }
        public int BranchId { get; set; }

        public int? JournalId { get; set; }
        public DateTime? JournalEntryDate { get; set; }

        public bool IsReturn { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string ErrorMessage { get; set; }

        // Relations
        [ForeignKey(nameof(PosTransTypeId))]
        public PosFinTransType PosFinTransType { get; set; }

        [ForeignKey(nameof(BranchId))]
        public Branch Branch { get; set; }



    }
}
