using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInHeaderService : IBaseService<StockInHeader>
    {
       
        IQueryable<StockInResultVm> GetDirectStockInHeader(string UserId);
        StockInRequestVm GetRequestHeader(int id);
        StockInRequestVm GetDirectRequestHeader(int id);
        IQueryable<StockInHeaderDto> GetStockIneHeaderInDetail();
    }
}
