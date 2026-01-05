using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISubItemService : IBaseService<SubItem>
    {
        List<SubItemVm> GetSubItems();
     
        SuccessMessageDto AddNewSubItem(SubItemVm subItemVm, string userName, string ipAddress);
    }
}
