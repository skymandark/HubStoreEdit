using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemPackageVm
    {
        public int BaseId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageCount { get; set; } = 1;
        public int PackageId { get; set; }
        public bool IsDefault { get; set; }
        public string PackageName { get; set; }
        public int PackageTransactionTypeId { get; set; }
        public string PackageTransactionTypeName { get; set; }
        public int LevelId { get; set; } = 1;

        public List<Package> PackagesList { get; set; }
        public List<PackageTransactionType> PackageTransactionTypesList { get; set; }

        public List<ItemPackageVm> ItemPackageVmList { get; set; }
    }
}
