using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
namespace CoreOne.HubStore.Contracts
{
    public interface ISellOrderHeaderService : IBaseService<SellOrderHeader>
    {
        List<SellOrderRequestVm> GetAllOrder();
        IQueryable<SellOrderVm> GetSellOrders();
        List<SellOrderRequestVm> GetAllOrderForIndex();
        void AddNewHeader(SellOrderRequestVm orderVm, string userName, string ipAddress);
        IQueryable<SellOrderHeaderRequestReault> GetSellOrderRequestList(string UserId);
        SellOrderHeaderRequestReault GetRequestHeader(int id);
        IQueryable<SellOrderReportIndexVm> GetSellOrderDetail();

        IQueryable<SellOrderHeaderForStockOutDto> GetSellOrderForStockOut(int clientId);
    }
}
