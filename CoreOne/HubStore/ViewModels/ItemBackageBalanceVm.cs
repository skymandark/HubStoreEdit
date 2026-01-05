using CoreOne.HubStore.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemBackageBalanceVm
    {
        private readonly IItemPackageService _itemPackageService;
        public int BaseId { get; set; }
        public int ItemId { get; set; }
        public int PackageCount { get; set; }
        public int PackageId { get; set; }
        public bool IsDefault { get; set; }
        public int PackageTransactionTypeId { get; set; }
        public int LevelId { get; set; } = 1;

        public int QuantityOfItemPackageInLevel1 { get; set; }

        public ItemBackageBalanceVm(IItemPackageService itemPackageService)
        {
            var t = _itemPackageService.QuantityOfItemPackageInLevel1(this.BaseId, this.ItemId);
            this.QuantityOfItemPackageInLevel1 = t;
        }
    }
}
