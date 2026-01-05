using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IMainItemFlagDefService : IBaseService<MainItemFlagDef>
    {
        List<MainItemFlagDefVm> GetMainItemDef();
        SuccessMessageDto AddNewMainItemDef(MainItemFlagDefVm mainItemFlagDefVm, string userName, string ipAddress);
    }
}
