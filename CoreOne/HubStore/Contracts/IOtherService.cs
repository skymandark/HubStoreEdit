using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IOtherService
    {
        decimal? GetSupplierTarget(int supplierId);
        IQueryable<PurchaseOrderHeaderDto> GetPurchaseOrderDetailWithoutAnyCommit();

    }
}
