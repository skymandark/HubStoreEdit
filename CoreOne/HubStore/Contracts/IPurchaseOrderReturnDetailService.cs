using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPurchaseOrderReturnDetailService : IBaseService<PurchaseOrderReturnDetail>
    {
        List<PurchaseOrderReturnDetailVm> GetPoReturnDetails(int id); 
    }
}
