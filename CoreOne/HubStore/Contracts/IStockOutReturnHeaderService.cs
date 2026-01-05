using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockOutReturnHeaderService : IBaseService<StockOutReturnHeader>
    {
        IQueryable<StockOutReturnIndexList> GetStockOutReturnRequestList(string userId);
        StockOutReturnHeaderRequest GetRequestHeader(int id);
        IQueryable<StockOutReturnHeaderRequest> GetReturnHeaderInDetail();
        IQueryable<SoReturnHeaderDto> GetSoReturnHeaderInDetail();
    }
}
