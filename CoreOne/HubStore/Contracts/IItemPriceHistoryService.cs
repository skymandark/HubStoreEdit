using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemPriceHistoryService : IBaseService<ItemPriceHistory>
    {
        IQueryable<ItemPriceHistoryVm> GetItemsPriceHistory();
        void AddNewItemPriceHistory(List<SendItemPriceHistory> data, string userName, string ipAddress);
    }
}
