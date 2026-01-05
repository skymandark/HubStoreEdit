using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IDataTempService : IBaseService<DataTemp>
    {
        DataTempVm GetTemp(int transactionTypeId, string userId);
        void ClearTempData(int transactionTypeId, string userId);
        void DeleteTemp(int transactionTypeId, string userId, int tempOrder);
        int GetTempCount(int transactionTypeId, string userId);
        void PostTemp(int transactionTypeId, string userId, string header, string detail, int tempOrder, bool isUpdate, string userName, string ipAddress);
        int GetLastTempOrder(int transactionTypeId, string userId);
    }
}
