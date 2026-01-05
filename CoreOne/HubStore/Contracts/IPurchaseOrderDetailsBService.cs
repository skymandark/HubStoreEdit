using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderDetailsBService : IBaseService<PurchaseOrderDetailB>
    {
        void AddNewDetail(PurchaseOrderBVm purchaseOrderVm, string userName, string ipAddress);
        SuccessMessageDto AddNewOrder(PurchaseOrderBVm purchaseOrderVm, string userName, string ipAddress);
    }
}
