using CoreOne.HubStore.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemCurrentBalanceVm
    {
        private readonly IItemPackageService _itemPackageService;
        public int BaseId { get; set; }
        public int Serial { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }
        public int BranchId { get; set; }
        public int ItemId { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public string BranchName { get; set; }
        public string ItemName { get; set; }

        public int ItemPackageId { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal ConsumerPrice { get; set; }
        public decimal NewConsumerPrice { get; set; }
        public int BalanceQuantity { get; set; }

        [StringLength(100)]
        public string BatchNumber { get; set; }



        public DateTime? EntryDate { get; set; }

        public bool Add { get; set; }

        public decimal PriceOfLevel1 { get; set; }

        public ItemCurrentBalanceVm(IItemPackageService itemPackageService , int itemPackageId , int itemId , decimal consumerPrice)
        {
            _itemPackageService = itemPackageService;
            var QuantityOfItemPackageInLevel1 = _itemPackageService.QuantityOfItemPackageInLevel1(itemPackageId, itemId);
            this.PriceOfLevel1 = consumerPrice * QuantityOfItemPackageInLevel1;
        }
    }
}
