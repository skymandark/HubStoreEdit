using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreOne.HubStore.Domain
{
    public class ItemCurrentBalance : BaseObject
    {
        [ForeignKey("BranchId")] public Branch Branch { get; set; }


        [ForeignKey("ItemId")] public Item Item { get; set; }


        public int BalanceQuantity { get; set; }


        //[Column(TypeName = "decimal(18,2)")] public decimal CostPrice { get; set; }

        [ForeignKey("ItemPackageId")]
        public ItemPackage ItemPackage { get; set; }
        public int ItemPackageId { get; set; }
        public int BranchId { get; set; }
        public int ItemId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        [Column(TypeName = "decimal(18,2)")] public decimal ConsumerPrice { get; set; }

        [StringLength(100)]
        public string BatchNumber { get; set; }
    }
}