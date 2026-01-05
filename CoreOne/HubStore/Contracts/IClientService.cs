using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientService : IBaseService<Client>
    {
        List<ClientVm> GetAllClients();
        List<ClientVm> GetClientsForIndex();
        SuccessMessageDto AddNewClient(ClientVm itemVm, string userName, string ipAddress);

        List<AutoCompleteDecimalStringDto> GetAccountIdAutoComplete(decimal term);
        List<AutoCompleteDecimalDto> GetAccountNameAutoComplete(string term);
        List<AutoCompleteDecimalStringDto> GetAccountNameDropDown();
        List<AutoCompleteDto> GetEmployeeIdAutoComplete(long term);
        List<AutoCompleteDto> GetAllEmployeeIdName();
        List<AutoCompleteStringDto> GetEmployeeNameAutoComplete(string term);
        List<AutoCompleteDto> GetEmployeeNameDropDown();

    }
}
