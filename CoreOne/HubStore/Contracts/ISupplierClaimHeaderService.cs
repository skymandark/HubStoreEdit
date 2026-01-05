using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierClaimHeaderService : IBaseService<SupplierClaimHeader>
    {
        IQueryable<SupplierClaimResultList> GetSupplierClaimForHeader(string UserId);
        SupplierClaimHeaderDto GetRequestHeader(int id);
        IQueryable<SupplierClaimHeaderDto> GetSupplierClaimHeaderInDetail();

        SupplierClaimDimmedVm GetDimmedData(int DocId, int TransactionTypeId);



    }
}
