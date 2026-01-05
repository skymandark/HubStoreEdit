using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientItemQuotaService : IBaseService<ClientItemQuota>
    {
        IQueryable<ClientItemQuotaDto> GetAllQuotas();
        SuccessMessageDto AddClientItemQuota(string UserId, string UserName, string IpAddress, ClientItemQuotaDto clientItemQuotaDto);
        SuccessMessageDto DeleteClientItemQuota(int id);
        List<ItemSellOrderVm> GetQuotaQuantity(int ClientId, List<ItemSellOrderVm> sellOrdersList, DateTime DocDate);
   }


}
