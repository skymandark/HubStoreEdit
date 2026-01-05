using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierItemPriceService : IBaseService<SupplierItemPrice>
    {
        List<SupplierItemPriceVm> GetAllIItemPrice();
        SuccessMessageDto AddNewPrice(SupplierItemPriceVm supplierItemPriceVm, string userName, string ipAddress);
        List<SupplierItemVm> GetSupplierItems(string models);
        IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrder(int supplierId, DateTime priceDate, DateTime PoDocDate);
        List<SupplierItemPriceDto> GetItemAndSupplierPrices(int supplierId, DateTime startDate);
        SuccessMessageDto AddNewSupplierPrice(SupplierItemPriceVm supplierItemPriceVm, string userName, string ipAddress);
        IQueryable<ItemPoVm> GetSupplierPurchaseOrderForItem(int supplierId, DateTime priceDate, DateTime PoDocDate , int itemId);

    }
}