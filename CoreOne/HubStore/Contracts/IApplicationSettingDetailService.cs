using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IApplicationSettingDetailService : IBaseService<ApplicationSettingDetail>
    {
        SuccessMessageDto AddNewFlag(ApplicationSettingVm applicationSettingVm, string userName, string ipAddress);
        bool OneSelectionHasMoreValue(ApplicationSettingVm applicationSettingVm);
        SuccessMessageDto AddFlagValues(List<FlagDetailVm> flagDetailList, string userName, string ipAddress);
    }
}
