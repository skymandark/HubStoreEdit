using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Extensions.Configuration;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class TruckService : BaseService<Truck>, ITruckService
    {

        private readonly IConfiguration _configuration;
        private readonly IApplicationSettingDetailService _applicationSettingDetailService;
        public TruckService(IRepository<Truck> repository, IConfiguration configuration,IApplicationSettingDetailService applicationSettingDetailService) : base(repository)
        {
            _applicationSettingDetailService = applicationSettingDetailService;
            _configuration = configuration;
        }


        public IQueryable<TruckVm> GetAllTrucks()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new TruckVm
            {
                BaseId = x.BaseId,
                NameArab = x.NameArab,
                CarModelNo = x.CarModelNo,
                CarPlate = x.CarPlate,
                ChassisNo = x.ChassisNo,
                EndOfRegDate = x.EndOfRegDate,
                DriverId = x.DriverId,
                EngineNo = x.EngineNo,
                NameEng = x.NameEng,
                RegCardNo = x.RegCardNo,
                Notes = x.Notes
            });
            return data;
        }


        public SuccessMessageDto DeleteTruck(int id)
        {
            var successModel = new SuccessMessageDto();
            var truckInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (truckInDb != null)
            {
                _repository.Delete(truckInDb);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم الحذف بنجاح";
            }
            return successModel;
        }

        public TruckVm GetTruckModel(int id)
        {
            var model = new TruckVm();
            model.Drivers = GetAllDrivers();
            if (id > 0)
            {
                var truckInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);

                if (truckInDb != null)
                {
                    model.BaseId = truckInDb.BaseId;
                    model.CarModelNo = truckInDb.CarModelNo;
                    model.CarPlate = truckInDb.CarPlate;
                    model.ChassisNo = truckInDb.ChassisNo;
                    model.DriverId = truckInDb.DriverId;
                    model.EndOfRegDate = truckInDb.EndOfRegDate;
                    model.EngineNo = truckInDb.EngineNo;
                    model.NameArab = truckInDb.NameArab;
                    model.NameEng = truckInDb.NameEng;
                    model.Notes = truckInDb.Notes;
                    model.RegCardNo = truckInDb.RegCardNo;
                    model.DriverId = truckInDb.DriverId.GetValueOrDefault();
                }
            }
            else
            {
                model.EndOfRegDate = DateTime.Now.Date;
            }

            return model;
        }

        public SuccessMessageDto Add_EditTruck(TruckVm truckVm, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (truckVm.BaseId == 0)
            {
                var model = new Truck();
                model.BaseId = _repository.GetMaxId();
                model.ActionDate = DateTime.Now;
                model.ActionType = "I";
                model.CarModelNo = truckVm.CarModelNo;
                model.CarPlate = truckVm.CarPlate;
                model.ChassisNo = truckVm.ChassisNo;
                model.EndOfRegDate = truckVm.EndOfRegDate;
                model.EngineNo = truckVm.EngineNo;
                model.NameArab = truckVm.NameArab;
                model.NameEng = truckVm.NameEng;
                model.Notes = truckVm.Notes;
                model.RegCardNo = truckVm.RegCardNo;
                model.DriverId = truckVm.DriverId;


                // Insert In Db
                _repository.Insert(model);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم إضافة العربة بكود رقم : " + model.BaseId + " بنجاح ";
            }
            else
            {
                var truckInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == truckVm.BaseId);

                if (truckInDb != null)
                {
                    truckInDb.CarModelNo = truckVm.CarModelNo;
                    truckInDb.CarPlate = truckVm.CarPlate;
                    truckInDb.ChassisNo = truckVm.ChassisNo;
                    truckInDb.EndOfRegDate = truckVm.EndOfRegDate;
                    truckInDb.EngineNo = truckVm.EngineNo;
                    truckInDb.NameArab = truckVm.NameArab;
                    truckInDb.NameEng = truckVm.NameEng;
                    truckInDb.Notes = truckVm.Notes;
                    truckInDb.RegCardNo = truckVm.RegCardNo;
                    truckInDb.DriverId = truckVm.DriverId;

                    // try to Update truck data in db
                    _repository.Update(truckInDb);
                    _repository.SaveChanges();
                    successModel.Success = true;
                    successModel.Message = "تم تعديل العربة بكود رقم : " + truckInDb.BaseId + " بنجاح ";
                }
            }

            return successModel;
        }

        public List<DriverDto> GetAllDrivers()
        {

            var drivingId = _applicationSettingDetailService.GetAll().AsQueryable().Where(x => x.BaseId == 2).Select(x => x.FlagValue).FirstOrDefault();
            var connectionString = _configuration.GetConnectionString("Payroll");
            var result = SqlQueryWithParameters("select * from EmployeeData empData Inner Join Contracts cont on empData.BaseId = cont.EmployeeId where cont.JobId = " + drivingId, connectionString);
            var data = result.AsEnumerable().Select(dataRow => new DriverDto()
            {
                BaseId = dataRow.Field<int>("BaseId"),
                NameArab = dataRow.Field<string>("NameArab")
            }).ToList();

            return data;
        }

        private string GetDriverName(int EmpId)
        {
            var connectionString = _configuration.GetConnectionString("Payroll");
            var result = SqlQueryWithParameters("SELECT * FROM EmployeeData Where BaseId = " + EmpId, connectionString);
            var data = result.AsEnumerable().Select(dataRow => new DriverDto()
            {
                NameArab = dataRow.Field<string>("NameArab")
            }).Select(x => x.NameArab).FirstOrDefault();
            return data;
        }
    }
}
