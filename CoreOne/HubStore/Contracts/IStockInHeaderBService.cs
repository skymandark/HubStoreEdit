using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInHeaderBService : IBaseService<StockInHeaderB>
    {
        List<StockInBVm> GetStockInHeader();
    }
}
