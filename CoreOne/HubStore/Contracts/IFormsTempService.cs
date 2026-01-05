using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;

namespace CoreOne.HubStore.Contracts
{
    public interface IFormsTempService : IBaseService<FormsTemp>
    {
        FormsTemp GetTemp(int transactionTypeId, string userId);
        void RemoveTemp(int transactionTypeId, string userId);
        int GetTempCount(int transactionTypeId, string userId);
        void PostTemp(int transactionTypeId, string userId, string header, string detail ,int detailCount, string userName , string ipAddress);
    }
}
