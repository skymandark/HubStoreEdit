using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class DistributionCycleService : BaseService<DistributionCycle>, IDistributionCycleService
    {

        private readonly IDistrictService _districtService;
        private readonly ITruckService _truckService;
        private readonly ITrafficLineService _trafficLineService;
        private readonly IConfiguration _configuration;
        private readonly IDayService _dayService;
        private readonly IApplicationSettingDetailService _applicationSettingDetailService;

        public DistributionCycleService(IRepository<DistributionCycle> repository, IDistrictService districtService, ITruckService truckService, ITrafficLineService trafficLineService, IConfiguration configuration, IDayService dayService,IApplicationSettingDetailService applicationSettingDetailService) : base(repository)
        {
            _applicationSettingDetailService = applicationSettingDetailService;
            _dayService = dayService;
            _districtService = districtService;
            _truckService = truckService;
            _trafficLineService = trafficLineService;
            _configuration = configuration;
        }

        public SuccessMessageDto Add_EditDistributionCycle(DistributionCycleDto distributionCycleDto, string userName, string IpAddress)
        {
            var successModel = new SuccessMessageDto();

            if (distributionCycleDto.cycles == null || distributionCycleDto.cycles.Count() <= 0)
            {
                successModel.Success = false;
                successModel.Message = "نأسف يجب إضافة دورة توزيع واحدة على الأقل لإتمام العملية بنجاح";

            }
            else
            {
                bool similarity = false;
                bool invalid = false;

                foreach (var item in distributionCycleDto.cycles)
                {
                    if (DateTime.Now.Date + item.FromTime < DateTime.Now.Date + item.ToTime) { continue; }
                    else
                    {
                        invalid = true;
                        successModel.Success = false;
                        successModel.Message = "نأسف لقد قمت بإدخال فترات غير صحيحة برجاء مراجعة الفترات جيدا قبل الإضافة او التعديل";
                        break;
                    }
                }


                if (invalid == false)
                {
                    distributionCycleDto.cycles = SerializeCycles(distributionCycleDto.cycles);
                    for (var i = 0; i < distributionCycleDto.cycles.Count(); i++)
                    {
                        if (similarity == false)
                        {
                            var currentFromTime = DateTime.Now.Date + distributionCycleDto.cycles[i].FromTime;
                            var currentToTime = DateTime.Now.Date + distributionCycleDto.cycles[i].ToTime;
                            var currentDayId = distributionCycleDto.cycles[i].DayId;

                            var sameDayList = distributionCycleDto.cycles.Where(x => x.DayId == currentDayId && x.Serial != distributionCycleDto.cycles[i].Serial).ToList();

                            for (var j = 0; j < sameDayList.Count(); j++)
                            {
                                var sameFromTime = DateTime.Now.Date + sameDayList[j].FromTime;
                                var sameToTime = DateTime.Now.Date + sameDayList[j].ToTime;

                                if ((sameFromTime < currentFromTime && sameToTime <= currentFromTime) || (sameFromTime >= currentToTime && sameToTime > currentToTime))
                                {
                                    continue;
                                }
                                else
                                {
                                    similarity = true;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (similarity == true)
                    {
                        successModel.Success = false;
                        successModel.Message = "نأسف لقد قمت بإدخال فترات متداخلة على نفس اليوم";
                    }
                    else
                    {

                        if (distributionCycleDto.BaseId == 0)
                        {
                            foreach (var item in distributionCycleDto.cycles)
                            {
                                var model = new DistributionCycle();
                                model.BaseId = _repository.GetMaxId();
                                model.ActionDate = DateTime.Now;
                                model.ActionType = "I";
                                model.DayId = item.DayId;
                                model.DriverId = (int?)item.DriverId;
                                model.FromTime = DateTime.Now.Date + item.FromTime;
                                model.ToTime = DateTime.Now.Date + item.ToTime;
                                model.TrafficLineId = distributionCycleDto.TrafficLineId;
                                model.TruckId = item.TruckId;
                                model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", IpAddress, ";");

                                // Try to Insert In Db
                                _repository.Insert(model);
                                _repository.SaveChanges();
                                successModel.Success = true;
                                successModel.Message = "تم إضافة دورة التوزيع بنجاح ";

                            }
                        }
                        else
                        {

                            var cyclesIds = new List<int>();
                            foreach (var item in distributionCycleDto.cycles)
                            {
                                var cycleInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == item.BaseId);

                                if (cycleInDb != null)
                                {
                                    cycleInDb.DayId = item.DayId;
                                    cycleInDb.DriverId = (int?)item.DriverId;
                                    cycleInDb.FromTime = DateTime.Now.Date + item.FromTime;
                                    cycleInDb.ToTime = DateTime.Now.Date + item.ToTime;
                                    cycleInDb.TruckId = item.TruckId;

                                    // try to update in db
                                    _repository.Update(cycleInDb);
                                    _repository.SaveChanges();
                                    cyclesIds.Add(cycleInDb.BaseId);
                                }
                                else
                                {
                                    var model = new DistributionCycle();
                                    model.BaseId = _repository.GetMaxId();
                                    model.ActionDate = DateTime.Now;
                                    model.ActionType = "I";
                                    model.DayId = item.DayId;
                                    model.DriverId = (int?)item.DriverId;
                                    model.FromTime = DateTime.Now.Date + item.FromTime;
                                    model.ToTime = DateTime.Now.Date + item.ToTime;
                                    model.TrafficLineId = distributionCycleDto.TrafficLineId;
                                    model.TruckId = item.TruckId;
                                    model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", IpAddress, ";");

                                    // Try to Insert In Db
                                    _repository.Insert(model);
                                    _repository.SaveChanges();
                                    cyclesIds.Add(model.BaseId);

                                }

                            }

                            var OndeletedCycles = _repository.GetAll().AsQueryable().Where(x => x.TrafficLineId == distributionCycleDto.TrafficLineId && (!cyclesIds.Contains(x.BaseId))).ToList();


                            // try to delete unWanted data

                            if (OndeletedCycles.Count > 0)
                            {
                                _repository.DeleteRange(OndeletedCycles);
                                _repository.SaveChanges();
                            }

                            successModel.Success = true;
                            successModel.Message = "تم تعديل دورة التوزيع بنجاح ";
                        }

                    }
                }
            }

            return successModel;
        }


        public List<CycleTableDto> SerializeCycles(List<CycleTableDto> list)
        {
            var serial = 1;
            foreach (var item in list)
            {
                item.Serial = serial;
                serial++;
            }
            return list;
        }
        public IQueryable<DistributionCycleDto> GetAllDistributionCycles()
        {

            var data = from distribution in _repository.GetAll().AsQueryable()
                       join trafficline in _trafficLineService.GetAll().AsQueryable() on distribution.TrafficLineId equals trafficline.BaseId
                       where distribution.BaseId == (from dist2 in _repository.GetAll().AsQueryable().Where(x => x.TrafficLineId == distribution.TrafficLineId) select new { BaseId = dist2.BaseId }).Min(x => x.BaseId)
                       select new DistributionCycleDto
                       {
                           BaseId = distribution.BaseId,
                           TrafficLineId = distribution.TrafficLineId,
                           TrafficLineName = trafficline.NameArab,
                           TruckId = distribution.TruckId,
                           DriverId = distribution.DriverId,
                           DriverName = "غير متوفر "
                       };


            return data;
        }

        public DistributionCycleDto GetDistributionModel(int id)
        {

            var model = new DistributionCycleDto();
            model.cycle = new CycleTableDto();
            var trafflciLinesInCycles = _repository.GetAll().AsQueryable().Select(x => x.TrafficLineId).Distinct().ToList();


            model.Days = _dayService.GetAll().ToList();
            model.Trucks = _truckService.GetAll().Select(x => new TruckVm { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
            model.Drivers = GetAllDrivers();

            if (id > 0)
            {

                var cycleInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                var TrafficCycles = _repository.GetAll().AsQueryable().Where(x => x.TrafficLineId == cycleInDb.TrafficLineId).ToList();
                if (cycleInDb != null)
                {
                    model.BaseId = cycleInDb.BaseId;
                    model.TrafficLineId = cycleInDb.TrafficLineId;
                    model.DaysCount = TrafficCycles.Count();
                    model.cycles = TrafficCycles.Select(x => new CycleTableDto
                    {
                        BaseId = x.BaseId,
                        DayId = x.DayId,
                        DriverId = x.DriverId.GetValueOrDefault(),
                        FromTime = x.FromTime.TimeOfDay,
                        ToTime = x.ToTime.TimeOfDay,
                        TruckId = x.TruckId
                    }).ToList();
                    model.TrafficLines = _trafficLineService.GetAll().AsQueryable().Select(x => new TrafficLineDto { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
                }

            }
            else
            {
                model.TrafficLines = _trafficLineService.GetAll().AsQueryable().Where(x => !trafflciLinesInCycles.Contains(x.BaseId)).Select(x => new TrafficLineDto { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
            }

            return model;
        }


        public List<DriverDto> GetAllDrivers()
        {
            var drivingId = _applicationSettingDetailService.GetAll().AsQueryable().Where(x => x.BaseId == 2).Select(x => x.FlagValue).FirstOrDefault();
            var connectionString = _configuration.GetConnectionString("Payroll");
            var result = SqlQueryWithParameters("select * from EmployeeData empData Inner Join Contracts cont on empData.BaseId = cont.EmployeeId where cont.JobId =" + drivingId, connectionString);
            var data = result.AsEnumerable().Select(dataRow => new DriverDto()
            {
                BaseId = dataRow.Field<int>("BaseId"),
                NameArab = dataRow.Field<string>("NameArab")
            }).ToList();

            return data;
        }

        public DistributionCycleDto GenerateCycles(DistributionCycleDto cycleModel)
        {
            var cycleList = new List<CycleTableDto>();
            if (cycleModel.Count > 0)
            {
                for (var i = 0; i < cycleModel.Count; i++)
                {
                    var model = new CycleTableDto();
                    model.BaseId = i;
                    model.Days = _dayService.GetAll().ToList();
                    model.DayId = _dayService.GetAll().AsQueryable().Where(x => x.BaseId == (i + 1)).Select(x => x.BaseId).FirstOrDefault();
                    model.Trucks = _truckService.GetAll().Select(x => new TruckVm { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
                    model.TruckId = _truckService.GetAll().AsQueryable().Where(x => x.BaseId == cycleModel.TruckId).Select(x => x.BaseId).FirstOrDefault();
                    model.Drivers = GetAllDrivers();
                    model.DriverId = GetAllDrivers().Where(x => x.BaseId == cycleModel.DriverId.GetValueOrDefault()).Select(x => x.BaseId).FirstOrDefault();
                    cycleList.Add(model);
                }

                cycleModel.cycles = cycleList;
            }

            return cycleModel;
        }

        public SuccessMessageDto DeleteCycle(int id)
        {
            var successModel = new SuccessMessageDto();
            var cycle = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (cycle != null)
            {
                var allCycles = _repository.GetAll().AsQueryable().Where(x => x.TrafficLineId == cycle.TrafficLineId).ToList();
                _repository.DeleteRange(allCycles);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم الحذف بنجاح";
            }

            return successModel;
        }

    }
}
