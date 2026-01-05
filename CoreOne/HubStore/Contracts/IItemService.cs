using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemService : IBaseService<Item>
    {
        IQueryable<ItemVm> GetAllItems();
        IQueryable<ItemVm> GetItemsBasics();
        List<ItemVm> GetItemsForIndex();
        SuccessMessageDto AddNewItem(ItemVm itemVm, string userName, string ipAddress);
        IQueryable<ItemPoVm> GetItemForPurchaseOrder();
        IQueryable<AlternativeSheetDto> GetAlternativesForItem(int ActiveIng, int ItemId,int MedicalFormId);

        void UpdateItemsFromPurchaseOrder(PurchaseOrderRequestReaultVM purchaseOrder, string userName, string userId, string ipAddress);

        void UpdateIsDeficient(List<PurchaseOrderDetailRequestDto> details);

        List<UpdateItemDto> GetUpdatedItem(DateTime lastUpdateDate);
        bool UpdatePrice(int itemId , decimal newPrice);

    }
}
