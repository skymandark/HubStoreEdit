using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockOutReturnDetailService : IBaseService<StockOutReturnDetail>
    {
        List<StockOutDetailDto> GetSoDetailForReturn(int orderId, string userId);
        List<StockOutDetailDto> GetSoDetailForEditReturn(int orderId, int requestId, string userId);

        List<StockOutReturnDetailVm> GetStockOutReturnRequestDetails(int id);

        bool IsSoReceivedCompleted(int sellOrderId);
        List<StockOutDetailForStockOutReturnVm> GetStockOutForNewStockOutReturn(int clientId, int sellOrderId);



     


    }
}
