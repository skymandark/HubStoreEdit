using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderHeaderService : IBaseService<PurchaseOrderHeader>
    {
        IQueryable<PurchaseOrderVm> GetAllOrder();
        IQueryable<PurchaseOrderVm> GetAllOrderFoSupplierId(int supplierId);
        List<PurchaseOrderVm> GetAllOrderForIndex();
        void AddNewHeader(PurchaseOrderVm orderVm, string userName, string ipAddress);
        IQueryable<RequestPurchaseOrderHeaderListResultVm> GetPurchaseOrderRequestList(string UserId);
        PurchaseOrderHeaderRequest GetRequestHeader(int id);
        PurchaseOrderHeaderRequest GetPurchaseOrderHeader(int id);
        IQueryable<PurchaseOrderHeaderDto> GetPurchaseOrderDetail();

    }
}
