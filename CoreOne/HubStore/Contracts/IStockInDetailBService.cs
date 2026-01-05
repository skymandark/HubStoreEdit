using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInDetailBService : IBaseService<StockInDetailB>
    {
        SuccessMessageDto AddNewStock(List<PoDetailForStockInB> poDetailForStock, string userName, string ipAddress);
        List<PoDetailForStockInB> ReadPurchaseOrder(int purchaseOrderId, int stockInId);
    }
}
