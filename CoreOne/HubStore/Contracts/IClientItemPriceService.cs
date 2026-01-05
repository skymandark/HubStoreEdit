using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
   public interface IClientItemService : IBaseService<ClientItemPrice>
    {
        IQueryable<ClientItemPriceVm> GetClientItemPrices();
        IQueryable<ItemSellOrderVm> GetClientItemForSellOrder(int ClientId,DateTime SoDocDate,int BranchId);
        List<ClientSectionVm> GetClientItemPriceSections(int DiscountValue,int ClientId);
        List<ClientMainItemsVm> GetGenericClientMainItems(int DiscountValue,int ClientId);
        List<ClientSubItemsVm> GetGenricSubItems(int DiscountValue,int ClientId);


        IQueryable<ClientItemsPriceVm> GenericGetAllItems(int DiscountValue,int ClientId);

        IQueryable<ItemSellOrderVm> GetClientItemForSellOrderAutoComplete(int ClientId, DateTime SoDocDate, int BranchId ,int itemId);

        //int GetBalanceForItem(int itemId, int itemPackageId , int branchId);

    }
}
