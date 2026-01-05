using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPharmaReplenishmentDetailService : IBaseService<PharmaReplenishmentDetail>
    {
        IQueryable<ReplenishmentDetailVm> GetReplenishmentDetailById(int id);
        SuccessMessageDto InsertReplenishmentDetail(ReplenishmentVm replenishment, int headerId, string userName, string ipAddress);
    }
}
