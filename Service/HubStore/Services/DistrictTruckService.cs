using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class DistrictTruckService : BaseService<DistrictTruck>, IDistrictTruckService
    {
        private readonly IRepository<DistrictTruck> _repository;

        public DistrictTruckService(IRepository<DistrictTruck> repository) : base(repository)
        {
            _repository = repository;
        }

        //public SuccessMessageDto AddNewTruckToDistrict(List<DistrictTruck> districtTruckVm, string userName, string ipAddress,int DistId)
        //{
        //    SuccessMessageDto model = new SuccessMessageDto();

        //    model.Success = false;
        //    model.Message = null;

        //    var districtTuck = new DistrictTruck();


        //    //var oldDistrictTruck = _repository.FindBy(x => x.TruckId) districtTruckVm.BaseId).AsNoTracking().ToList();

        //    List<int> getdist = null;

        //    foreach (var dist in districtTruckVm)
        //    {
        //        getdist.Add(dist.TruckId);
        //    }

        //    var oldDistrictTruck = _repository.GetAll().Where(a => a.DistrictId == DistId);


        //    //Delete First
        //    if (oldDistrictTruck.Any())
        //    {
        //        _repository.DeleteRange(oldDistrictTruck);
        //        _repository.SaveChanges();
        //    }
        //    //Add All Again
        //    foreach (var item in districtTruckVm)
        //    {
        //        districtTuck.BaseId = _repository.GetMaxId();
        //        districtTuck.TruckId = item.TruckId;
        //        districtTuck.DistrictId = item.DistrictId;
        //        districtTuck.ActionType = "I";
        //        districtTuck.ActionDate = DateTime.Now;
        //        districtTuck.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
        //        districtTuck.Hide = false;
        //        _repository.Insert(districtTuck);
        //        _repository.SaveChanges();
        //    }
        //    model.Message = "تم حفظ المناطق لهذه العربة بنجاح";
        //    model.Success = true;


        //    return model;
        //}

        //public SuccessMessageDto AddNewTruckToDistrict(DistrictTruckVm districtTruckVm, string userName, string ipAddress, int DistId)
        //{
        //    SuccessMessageDto model = new SuccessMessageDto();

        //    model.Success = false;
        //    model.Message = null;

        //    var districtTuck = new DistrictTruck();


        //    var oldDistrictTruck = _repository.FindBy(x => x.DistrictId == districtTruckVm.BaseId).AsNoTracking().ToList();

        //    //Delete First
        //    if (oldDistrictTruck.Any())
        //    {
        //        _repository.DeleteRange(oldDistrictTruck);
        //        _repository.SaveChanges();
        //    }
        //    //Add All Again
        //    foreach (var item in districtTruckVm.SelectedValues)
        //    {
        //        districtTuck.BaseId = _repository.GetMaxId();
        //        districtTuck.DistrictId = districtTruckVm.BaseId;
        //        districtTuck.TruckId = item;
        //        districtTuck.ActionType = "I";
        //        districtTuck.ActionDate = DateTime.Now;
        //        districtTuck.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
        //        districtTuck.Hide = false;
        //        _repository.Insert(districtTuck);
        //        _repository.SaveChanges();
        //    }
        //    model.Message = "تم حفظ العربات لهذه المناطق بنجاح";
        //    model.Success = true;


        //    return model;
        //}

        //public void AddNewTruckToDistrict(DistrictTruck districtTruckvm, string userName, string ipAddress)
        //{
        //    throw new NotImplementedException();
        //}

        //public void AddNewTruckToDistrict(DistrictTruck districtTruckvm, string userName, string ipAddress, int DistId)
        //{
        //    throw new NotImplementedException();
        //}
        //public void AddNewTruckToDistrict(DistrictTruck districtTruckvm, string userName, string ipAddress, int DistId)
        //{
        //    SuccessMessageDto model = new SuccessMessageDto();

        //    model.Success = false;
        //    model.Message = null;

        //    var districtTuck = new DistrictTruck();

        //    var oldDistrictTruck = _repository.FindBy(x => x.DistrictId == districtTruckVm.BaseId).AsNoTracking().ToList();

        //    //Delete First
        //    if (oldDistrictTruck.Any())
        //    {
        //        _repository.DeleteRange(oldDistrictTruck);
        //        _repository.SaveChanges();
        //    }
        //    //Add All Again
        //    foreach (var item in districtTruckVm.SelectedValues)
        //    {
        //        districtTuck.BaseId = _repository.GetMaxId();
        //        districtTuck.DistrictId = districtTruckVm.BaseId;
        //        districtTuck.TruckId = item;
        //        districtTuck.ActionType = "I";
        //        districtTuck.ActionDate = DateTime.Now;
        //        districtTuck.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
        //        districtTuck.Hide = false;
        //        _repository.Insert(districtTuck);
        //        _repository.SaveChanges();
        //    }
        //    model.Message = "تم حفظ العربات لهذه المناطق بنجاح";
        //    model.Success = true;


        //    return model;
        //}
        public void AddNewTruckToDistrict(List<int> Truckid, string userName, string ipAddress, int DistId)
        {

            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            DistrictTruck districtTuck = new DistrictTruck();


            //var oldDistrictTruck = _repository.FindBy(x => x.TruckId) districtTruckVm.BaseId).AsNoTracking().ToList();

            //List<int> getdist = null;

            //foreach (var dist in districtTruckvm)
            //{
            //    getdist.Add(dist.TruckId);
            //}


            var oldDistrictTruck = _repository.GetAll().Where(a => a.DistrictId == DistId);


            //Delete First
            if (oldDistrictTruck.Any())
            {
                _repository.DeleteRange(oldDistrictTruck);
                _repository.SaveChanges();
            }


            var srl = 0;
            //Add All Again
            foreach (var item in Truckid)
            {


                districtTuck.BaseId = _repository.GetMaxId();
                districtTuck.TruckId = item;
                districtTuck.DistrictId = DistId;
                districtTuck.ActionType = "I";
                districtTuck.ActionDate = DateTime.Now;
                districtTuck.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                districtTuck.Hide = false;
                _repository.Insert(districtTuck);
                _repository.SaveChanges();
                //_repository.SaveChanges();

            }

            model.Message = "تم حفظ المناطق لهذه العربة بنجاح";
            model.Success = true;



        }
    }
}
