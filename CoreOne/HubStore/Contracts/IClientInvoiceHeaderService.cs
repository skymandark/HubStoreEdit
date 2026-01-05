using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientInvoiceHeaderService : IBaseService<ClientInvoiceHeader>
    {
        IQueryable<ClientInvoiceListIndex> GetInvoiceForHeader(string userId);
        ClientInvoiceHeaderVm GetRequestHeader(int id);
        IQueryable<ClientInvoiceHeaderDto> GetClientInvoiceHeaderInDetail();
     
    }
}
