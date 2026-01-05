using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IDistrictService : IBaseService<District>
    {
        //SuccessMessageDto AddNewTruckToDistrict(DistrictTruck districtTruck, string userName, string ipAddress);
    }


}
