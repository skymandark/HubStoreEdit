using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IMainItemService  : IBaseService<MainItem>
    {
        List<MainItemVm> GetMainItems();
      
        SuccessMessageDto AddNewMainItem(MainItemVm mainItemVm, string userName, string ipAddress);
    }
}
