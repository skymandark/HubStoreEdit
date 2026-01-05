using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierInvoiceHeaderService : IBaseService<SupplierInvoiceHeader>
    {
       IQueryable<InvoiceResultVm> GetInvoiceForHeader(string UserId);
       InvoiceVm GetRequestHeader(int id);
       IQueryable<SupplierInvoiceHeaderDto> GetSupplierInvoiceHeaderInDetail();
        SupplierInvoiceHeaderDto ReadInvoiceHeader(int purchaseOrderId, int supplierId);
    }
}
