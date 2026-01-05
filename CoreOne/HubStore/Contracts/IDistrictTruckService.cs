using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IDistrictTruckService : IBaseService<DistrictTruck>
    {
        void AddNewTruckToDistrict(List<int> Truckid, string userName, string ipAddress, int DistId);
        //SuccessMessageDto AddNewDistrictToTruck(DistrictTruckVm districtTruckVm, string userName, string ipAddress);
        //SuccessMessageDto AddNewTruckToDistrict(DistrictTruckVm districtTruckVm, string userName, string ipAddress);
        //void AddNewTruckToDistrict(List<DistrictTruck> districtTruckvm, string userName, string ipAddress, int DistId);
    }
}
