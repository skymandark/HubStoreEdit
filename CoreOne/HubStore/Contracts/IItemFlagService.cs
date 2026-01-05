using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemFlagService : IBaseService<ItemFlagDetail>
    {
        List<ItemFlagsVm> GetItemFlags();
        void AddNewDetail(ItemFlagsVm itemFlagsVm, string userName, string ipAddress);
        SuccessMessageDto AddNewFlag(ItemFlagsVm itemFlagsVm, string userName, string ipAddress);

        SuccessMessageDto AddMasterFlag(ItemFlagsVm itemFlagsVm, string userName, string ipAddress);

    }
}
