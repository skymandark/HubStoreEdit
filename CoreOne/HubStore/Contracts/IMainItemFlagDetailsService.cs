using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IMainItemFlagDetailsService : IBaseService<MainItemFlagDetail>
    {
        List<MainItemFlagDetailVm> GetMainItemDetail();
        SuccessMessageDto AddNewMainItemDetails(MainItemFlagDetailVm mainItemFlagDetailVm, string userName, string ipAddress);

    }
}
