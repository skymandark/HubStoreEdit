using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockOutHeaderService : IBaseService<StockOutHeader>
    {
        IQueryable<StockOutListIndex> GetStockOutRequestList(string userId);
        StockOutHeaderVm GetRequestHeader(int id); 
        IQueryable<StockOutHeaderDto> GetStockOutHeaderInDetail();
        IQueryable<StockOutHeaderDto> GetStockOutHeaderById(int purchaseOrderId);
        List<SellOrderVm> GetSellOrdersForStockOut();
        SuccessMessageDto UpdateReviewId(List<StockOutCompare> stockOutReviews);
        SuccessMessageDto CancelStockOut(int stockOutHeaderId, string userId);
    }
}
