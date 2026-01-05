using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientRequestedItemService : IBaseService<ClientRequestedItem>
    {
        SuccessMessageDto AddNewClientRequestedItem(int clientId, int itemId, int askQuantity, int balanceQuantity,
            string userName, string ipAddress);
       IQueryable<LostSalesReportVm>  GetLostSalesData(bool IsGrouped);

        IQueryable<SellOrderLostItemsDto> GetLostItems();
        SuccessMessageDto UpdateDeliverState(List<DeliveredItemVm> deliveredItemVms);
    }
}
