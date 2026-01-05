using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemPackageService : IBaseService<ItemPackage>
    {
        SuccessMessageDto AddNewItemPackage(ItemPackageVm itemPackageVm, string userName, string ipAddress);

        int QuantityOfItemPackageInLevel1(int itemPackageId , int itemId);

        decimal GetPriceOfLevel1(int itemPackageIdInBalance , decimal priceInBalance , int itemId);

        int ToLowestPackage(int itemid , int quantity , int fromItemPackageId);
        int FromLowestPackage(int itemid , int quantity , int ToItemPackageId);
    }
}
