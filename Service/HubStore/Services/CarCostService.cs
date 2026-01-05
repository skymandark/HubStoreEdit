using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class CarCostService : BaseService<CarCost>, ICarCostService
    {
        private readonly ICarCostDefService _carCostDefService;
        private readonly ITruckService _truckService;
        public CarCostService(IRepository<CarCost> repository, ITruckService truckService, ICarCostDefService carCostDefService) : base(repository)
        {
            _truckService = truckService;
            _carCostDefService = carCostDefService;
        }

        public SuccessMessageDto Add_EditCarCost(CarCostDto carCostDto, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (carCostDto.BaseId == 0)
            {
                var model = new CarCost();
                model.BaseId = _repository.GetMaxId();
                model.ActionDate = DateTime.Now;
                model.ActionType = "I";
                model.Amount = carCostDto.Amount;
                model.CarCostDefId = carCostDto.CarCostDefId;
                model.Description = carCostDto.Description;
                model.DocHeaderId = null;
                model.Hide = false;
                model.KmNumber = carCostDto.KmNumber;
                model.ProcessDate = carCostDto.ProcessDate;
                model.TruckId = carCostDto.TruckId;
                model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");

                // try to insert in Db
                _repository.Insert(model);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم إضافة التكلفة برقم :" + model.BaseId + " بنجاح ";
            }
            else
            {
                var carCostInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == carCostDto.BaseId);

                if (carCostDto != null)
                {
                    carCostInDb.Amount = carCostDto.Amount;
                    carCostInDb.CarCostDefId = carCostDto.CarCostDefId;
                    carCostInDb.Description = carCostDto.Description;
                    carCostInDb.KmNumber = carCostDto.KmNumber;
                    carCostInDb.TruckId = carCostDto.TruckId;

                    // Try to Update in Db
                    _repository.Update(carCostInDb);
                    _repository.SaveChanges(); successModel.Success = true;
                    successModel.Message = "تم تعديل التكلفة برقم :" + carCostInDb.BaseId + " بنجاح ";

                }
            }
            return successModel;
        }

        public SuccessMessageDto DeleteCarCost(int id)
        {
            var successModel = new SuccessMessageDto();
            var carCost = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (carCost != null)
            {
                _repository.Delete(carCost);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم الحذف بنجاح";
            }
            return successModel;
        }

        public IQueryable<CarCostDto> GetAllCarsCosts()
        {
            var data = from carCost in _repository.GetAll().AsQueryable()
                       join truck in _truckService.GetAll().AsQueryable() on carCost.TruckId equals truck.BaseId
                       join carCostDef in _carCostDefService.GetAll().AsQueryable() on carCost.CarCostDefId equals carCostDef.BaseId
                       select new CarCostDto
                       {
                           BaseId = carCost.BaseId,
                           Amount = carCost.Amount,
                           CarCostDefId = carCost.CarCostDefId,
                           Description = carCost.Description,
                           KmNumber = carCost.KmNumber,
                           ProcessDate = carCost.ProcessDate,
                           TruckId = carCost.TruckId,
                           TruckName = truck.NameArab,
                           CarCostDefName = carCostDef.NameArab
                       };
            return data;
        }

        public CarCostDto GetCarCostModel(int id)
        {
            var model = new CarCostDto();
            model.Trucks = _truckService.GetAll().AsQueryable().Select(x => new TruckVm { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
            model.CarCostDefs = _carCostDefService.GetAll().ToList();

            if (id > 0)
            {
                var carCostInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (carCostInDb != null)
                {
                    model.BaseId = carCostInDb.BaseId;
                    model.Amount = carCostInDb.Amount;
                    model.Description = carCostInDb.Description;
                    model.KmNumber = carCostInDb.KmNumber;
                    model.ProcessDate = carCostInDb.ProcessDate;
                    model.TruckId = carCostInDb.TruckId;
                    model.CarCostDefId = carCostInDb.CarCostDefId;
                    model.TruckName = _truckService.GetAll().AsQueryable().Where(x => x.BaseId == model.TruckId).Select(x => x.NameArab).FirstOrDefault();
                }
            }
            else
            {
                model.ProcessDate = DateTime.Now;
            }

            return model;

        }
    }
}
