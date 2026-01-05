using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientClaimDetailService : IBaseService<ClientClaimDetail>
    {
        List<ClaimReturnInvoiceDto> GetReturnAndInvoiceForClaim(int sellOrderId, int clientId);
        List<ClientClaimDetailType> GetRequestDetail(int id);
    }
}
