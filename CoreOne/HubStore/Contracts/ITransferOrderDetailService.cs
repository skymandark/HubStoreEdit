using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface ITransferOrderDetailService : IBaseService<TransferOrderDetail>
    {
        List<TransferOrderDetailsDto> GetRequestDetails(int id);
        IEnumerable<TransferOrderDetailsDto> GetTransferOrderDetails(int id, string userId);
        IEnumerable<TransferOrderDetailsDto> GetTransferOrderDetailsForEdit(int id, string userId,int RequestId);
        IQueryable<TransferOrderDetailsVm> GetTransferOrderDetailsById(int id);
        IQueryable<ItemTransferOrderVm> GetItemsForTransferOrder(DateTime SoDocDate, int BranchId,string userId);
        bool UpdateRequestDetailsQuantities(int requestId, List<TransferOrderDetailsDto> updatedDetails);
    }
}
