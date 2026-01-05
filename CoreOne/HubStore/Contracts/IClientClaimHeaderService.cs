using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientClaimHeaderService : IBaseService<ClientClaimHeader>
    {
        IQueryable<ClientClaimIndexList> GetClientClaimForHeader(string userId);
        ClientClaimHeaderVm GetRequestHeader(int id);

        IQueryable<ClientClaimHeaderDto> GetClientClaimHeaderInDetail();
    }
}
