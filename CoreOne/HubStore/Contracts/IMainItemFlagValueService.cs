using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IMainItemFlagTypeService : IBaseService<MainItemFlagType>
    {
        List<MainItemFlagTypeVm> GetMainItemDetailValue();
        SuccessMessageDto AddNewMainItemDetails(MainItemFlagTypeVm mainItemFlagTypeVm, string userName, string ipAddress);
    }
}
