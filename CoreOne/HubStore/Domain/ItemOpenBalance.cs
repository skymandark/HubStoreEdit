using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


namespace CoreOne.HubStore.Domain
{
    public class ItemOpenBalance : BaseObject
    {


        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }

        public int OpenQuantity { get; set; }
        public int BalanceQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        public int PackageId { get; set; }

        [ForeignKey("PackageId")]
        public Package Package { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime StockDate { get; set; }





        //Unique Properties

        public int BranchId { get; set; }

        public int ItemId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal ConsumerPrice { get; set; }

        [StringLength(100)]
        public string BatchNumber { get; set; }
        public decimal Balance { get; set; }
    }
}
