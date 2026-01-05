using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierService : IBaseService<Supplier>
    {
        List<AutoCompleteDecimalStringDto> GetAccountIdAutoComplete(decimal term);
        List<AutoCompleteDecimalDto> GetAccountNameAutoComplete(string term);
        List<AutoCompleteDecimalStringDto> GetAccountNameDropDown();
        List<AutoCompleteDto> GetEmployeeIdAutoComplete(long term);
        List<AutoCompleteStringDto> GetEmployeeNameAutoComplete(string term);
        List<AutoCompleteDto> GetEmployeeNameDropDown();
    }
}
