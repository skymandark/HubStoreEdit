using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class TrafficLineService : BaseService<TrafficLine>, ITrafficLineService
    {
        private readonly IDistrictService _districtService;
        private readonly IClientService _clientService;
        public TrafficLineService(IRepository<TrafficLine> repository, IDistrictService districtService, IClientService clientService) : base(repository)
        {
            _districtService = districtService;
            _clientService = clientService;
        }

        public SuccessMessageDto Add_EditTrafficLine(TrafficLineDto trafficLine, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (trafficLine.BaseId == 0)
            {
                var model = new TrafficLine();
                model.BaseId = _repository.GetMaxId();
                model.NameArab = trafficLine.NameArab;
                model.Notes = trafficLine.Notes;
                model.DistrictId = trafficLine.DistrictId;
                model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                model.Hide = false;
                model.ActionType = "I";
                model.ActionDate = DateTime.Now;

                // Try to Insert in Db
                _repository.Insert(model);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم إضافة خط السير بكود رقم : " + model.BaseId + " بنجاح ";

            }
            else
            {
                var trafficLineInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == trafficLine.BaseId);

                if (trafficLineInDb != null)
                {
                    trafficLineInDb.NameArab = trafficLine.NameArab;


                    // try to Update in Db
                    _repository.Update(trafficLineInDb);
                    _repository.SaveChanges();
                    successModel.Success = true;
                    successModel.Message = "تم تعديل خط السير بكود رقم : " + trafficLineInDb.BaseId + " بنجاح ";
                }

            }
            return successModel;
        }

   

        public IQueryable<TrafficLineDto> GetAllTrafficLines()
        {
            var data = from trafficLine in _repository.GetAll().AsQueryable()
                       join district in _districtService.GetAll().AsQueryable() on trafficLine.DistrictId equals district.BaseId
                       select new TrafficLineDto
                       {
                           BaseId = trafficLine.BaseId,
                           NameArab = trafficLine.NameArab,
                           DistrictId = trafficLine.DistrictId,
                           DistrictName = district.Name_Arab
                       };
            return data;
        }

        public TrafficLineDto GetTrafficLineModel(int id)
        {
            var model = new TrafficLineDto();

            if (id > 0)
            {
                var trafficLine = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                model.Districts = _districtService.GetAll().Select(x => new DistrictVM { BaseId = x.BaseId, Name_Arab = x.Name_Arab }).ToList();
                if (trafficLine != null)
                {
                    model.BaseId = trafficLine.BaseId;
                    model.DistrictId = trafficLine.DistrictId;
                    model.NameArab = trafficLine.NameArab;
                }
            }
            else
            {

                var districtIds = _repository.GetAll().Select(x => x.DistrictId).ToList();
                model.Districts = _districtService.GetAll().AsQueryable().Where(x => !districtIds.Contains(x.BaseId)).Select(x => new DistrictVM { BaseId = x.BaseId, Name_Arab = x.Name_Arab }).ToList();

            }

            return model;
        }


    }
}
