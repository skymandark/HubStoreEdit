using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderDetailsService : IBaseService<PurchaseOrderDetail>
    {
        void AddNewDetail(PurchaseOrderVm purchaseOrderVm, string userName, string ipAddress);
        SuccessMessageDto AddNewOrder(PurchaseOrderVm purchaseOrderVm, string userName, string ipAddress);
        List<PurchaseOrderDetailRequest> GetRequestDetails(int id);
        List<PurchaseOrderDetailRequest> GetPurchaseOrderDetails(int id);

        IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrder(int supplierId, DateTime priceDate, DateTime PoDocDate);


        //PurchaseOrderUpdate

        void UpdatePurchaseOrder(PurchaseOrderRequestReaultVM purchaseOrder, string userName, string userId, string ipAddress);
        IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrderUpdate(int supplierId, DateTime priceDate, DateTime poDocDate, int purchaseOrderId);

        IQueryable<ChangeInPriceDto> GetChangeInPrices(DateTime fromDate, DateTime toDate, decimal? percent);
    }
}
