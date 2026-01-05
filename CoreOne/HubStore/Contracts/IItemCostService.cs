using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemCostService : IBaseService<ItemCost>
    {
        /// <summary>
        /// To Get Item Cost Form Any StockIn
        /// </summary>
        /// <param name="balance"></param>
        /// <returns>Item Cost ValueIn</returns>
        decimal GetItemCostValueIn(ItemBalanceDto balance);

        /// <summary>
        /// To Get Item Cost Form Any StockOut
        /// </summary>
        /// <param name="balance"></param>
        /// <returns>Item Cost ValueOut</returns>
        decimal GetItemCostValueOut(ItemBalanceDto balance);

        public List<ItemCurrentBalance> UpdateCost(List<NewItemBalanceVM> item, int requestDefId);
        public List<ItemCurrentBalance> UpdateCostOneLevel(List<NewItemBalanceVM> item, int requestDefId);
        //public void UpdateCost2(NewItemBalanceVM item);

    }
}
