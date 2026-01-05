using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemBalanceService
    {
        IEnumerable<ItemTransactionVM> ItemTransactionSheet(int ItemId, DateTime StartDate, DateTime EndDate, int branchId);
        decimal GetItemOpenBalance(int ItemId, int branchId);
        decimal GetItemCurrentBalance(int ItemId, int branchId);
        //decimal GetItemBalanceValue(int itemId, int branchId);
      
        DateTime GetLastUpdated(int ItemId, int branchId);
        //ItemTransactionVM GetLastTransaction(int itemId, int branchId);
        IQueryable<ItemsTransactionsDto> GetItemsTransactions(DateTime fromDate, DateTime toDate);
      
       
    }
}
