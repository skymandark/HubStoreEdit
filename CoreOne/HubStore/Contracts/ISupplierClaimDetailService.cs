using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierClaimDetailService : IBaseService<SupplierClaimDetail>
    {
        List<ClaimReturnInvoiceVm> GetReturnAndInvoiceForClaim(int purchaseOrderId , int supplierId);
        List<SupplierClaimDetail> GetRequestDetail(int id);
      
     
    }
}
