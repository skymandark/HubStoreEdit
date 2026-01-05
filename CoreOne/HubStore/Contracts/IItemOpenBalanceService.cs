using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemOpenBalanceService : IBaseService<ItemOpenBalance>
    {
        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //IQueryable<ItemOpenBalanceVm> GetItemOpenBalance();
        IQueryable<AllItemBalancesVm> GetAllItemBalances();
   //     IQueryable<ItemOpenBalanceStockReport> GetItemOpenBaslancesForStockReport(int BranchId);
    //    IEnumerable<ItemOpenBalanceVm> GetItemOpenBalanceForStockOut(int itemId, int requestId);

    }
}
