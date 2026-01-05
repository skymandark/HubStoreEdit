using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
namespace CoreOne.HubStore.Contracts
{
    public interface ISellOrderDetailsService : IBaseService<SellOrderDetails>
    {

        void AddNewDetail(SellOrderRequestVm SellOrderRequestVm, string userName, string ipAddress);
        SuccessMessageDto AddNewOrder(SellOrderRequestVm SellOrderRequestVm, string userName, string ipAddress);
        List<SellOrderDetailsDto> GetRequestDetails(int id);

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //List<SellOrderDetailsVm> GetAllSellOrderDetails();
        List<SellOrderDetailsVm> SellOrderPrevDiscounts(int ItemId, int ClientId);

    }
}
