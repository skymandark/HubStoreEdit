using System.ComponentModel.DataAnnotations.Schema;

namespace CoreOne.HubStore.Domain
{
    public class ItemCost : BaseObject
    {
        [ForeignKey("BranchId")] public Branch Branch { get; set; }
        public int BranchId { get; set; }


        [ForeignKey("ItemId")] public Item Item { get; set; }
        public int ItemId { get; set; }

        //public int ItemPackageId { get; set; }
        //[ForeignKey("ItemPackageId")]
        //public ItemPackage ItemPackage { get; set; }

        [Column(TypeName = "decimal(18,2)")] public decimal CostValue { get; set; }
    }
}