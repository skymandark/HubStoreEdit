using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderReturnHeaderService : IBaseService<PurchaseOrderReturnHeader>
    {
        IQueryable<RequestPurchaseOrderReturnHeaderListResultVm> GetPurchaseOrderReturnRequestList(string UserId);
        PurchaseOrderReturnHeaderRequest GetRequestHeader(int id);
        IQueryable<PoReturnHeaderDto> GetPoReturnHeaderInDetail();

        PurchaseOrderReturnVm GetPurchaseOrderReturnHeader(int PurchaseOrderId, int supplierId);

    }
}
