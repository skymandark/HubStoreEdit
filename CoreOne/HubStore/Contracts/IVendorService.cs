using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IVendorService : IBaseService<Vendor>
    {
        IQueryable<VendorsVm> GetAllVendors();
        SuccessMessageDto AddNewVendor(VendorsVm vendorsVm, string userName,string ipAddress);
        SuccessMessageDto DeleteVendor(int id);

    }
}
