using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace CoreOne.HubStore.Contracts
{
    public interface IStockOutDetailService : IBaseService<StockOutDetail>
    {
        List<CoDetailIStockOut> GetCoDetailForStockOut(int sellOrderId, string userId, int branchId);
        List<CoDetailIStockOut> GetCoDetailForEditStockOut(int sellOrderId, int requestId, string userId, int branchId);
        List<StockOutDetailVm> GetStockOutRequestDetails(int id);
        List<TransferOrderDetailsDto> GetStockOutTotalsByTransferId(int transferId);
    }
}
