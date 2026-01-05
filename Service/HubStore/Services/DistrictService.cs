using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class DistrictService : BaseService<District>, IDistrictService
    {
        //private readonly IDistrictTruckService _districtTruckService;
        private readonly IRepository<District> _repository;

        public DistrictService(IRepository<District> repository ) : base(repository)
        {
          

            _repository = repository;
        }

        //public DistrictService(IRepository<District> repository,int[] TruckId)
        //{
        //    var districtId = _repository.GetMaxId();
        //    _repository = repository;
        //    var model = new DistrictTruck();
        //    model.DistrictId = _repository.
        //   var ss = _districtTruckService.Insert()

            

        //}
        //public SuccessMessageDto AddNewTruckToDistrict(DistrictTruckVm districtTruckVm, string userName, string ipAddress)
        //{



        //    throw new NotImplementedException();
        //}

        //public SuccessMessageDto AddNewTruckdist(List<DistrictTruck> districtTruckVm, string userName, string ipAddress, int DistId)
        //{

        //       var districtId = _repository.GetMaxId();

        //    _districtTruckService.AddNewTruckToDistrict(districtTruckvm, userName, ipAddress);
             

        //    return _districtServiceImplementation.AddNewTruckToDistrict(districtTruck, userName, ipAddress);
        //}

        //public SuccessMessageDto AddNewTruckToDistrict(DistrictTruck districtTruck, string userName, string ipAddress)
        //{
        //    throw new NotImplementedException();
        //}
        //public SuccessMessageDto AddNewTruckToDistrict(DistrictTruck districtTruck, string userName, string ipAddress)
        //{





        //    throw new NotImplementedException();
        //}
    }
}
