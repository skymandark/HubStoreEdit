using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface ITransferOrderHeaderService : IBaseService<TransferOrderHeader>
    {
        IQueryable<RequestTransferOrderHeaderDto> GetTransferOrderRequestList(string UserId);
        IQueryable<TransferOrderHeaderVm> GetAllTransferOrder();
       TransferOrderHeaderVm GetTransferOrderById(int id);
 
        RequestTransferOrderHeaderDto GetRequestHeader(int id);
        IQueryable<RequestTransferOrderHeaderDto> GetUnSpentOrders(int FromBranchId);


    }

}
