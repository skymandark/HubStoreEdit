using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockOutReviewService :IBaseService<StockOutReview>
    {
        public SuccessMessageDto AddStockOutCompares(string userId,string userName,string iPAddress,List<StockOutCompare> stockOutReviews);

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //List<StockOutCompare> CheckStockOutWithSellOrderQuantity(int stockOutId);

    }
}
