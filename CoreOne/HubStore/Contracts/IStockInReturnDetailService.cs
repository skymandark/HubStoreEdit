using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInReturnDetailService : IBaseService<StockInReturnDetail>
    {
        List<StockInDetailForStockInReturnVm> GetSiDetailForReturn(int supplierId, int purchaseOrderId);
        List<StockInDetailForStockInReturnVm> GetSiDetailForEditReturn(int requestId);

        List<StockInReturnDetailVm> GetStockInReturnRequestDetails(int id);
        List<StockInReturnDetailVm> GetStockInReturnDetails(int id);

        //List<StockOutDetailForStockOutReturnVm> GetStockInForNewStockOutReturn(int clientId);
    }
}
