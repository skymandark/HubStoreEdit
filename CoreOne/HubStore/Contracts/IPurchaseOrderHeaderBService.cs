using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderHeaderBService : IBaseService<PurchaseOrderHeaderB>
    {
        List<PurchaseOrderBVm> GetAllOrder();
        List<PurchaseOrderBVm> GetAllOrderForIndex();
        void AddNewHeader(PurchaseOrderBVm orderHeaderVm, string userName, string ipAddress);
    }
}
