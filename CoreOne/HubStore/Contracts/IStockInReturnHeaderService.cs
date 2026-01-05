using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInReturnHeaderService : IBaseService<StockInReturnHeader>
    {
        IQueryable<StockInReturnListType> GetStockInReturnRequestList(string userId);
        StockInReturnHeaderVm GetRequestHeader(int id);
        StockInReturnHeaderVm GetStockInReturnHeaderById(int id);
        IQueryable<StockInReturnHeaderVm> GetStockInReturnHeader();

        StockInReturnHeaderVm GetStockInReturnHeader(int PurchaseOrderId, int supplierId);
    }
}
