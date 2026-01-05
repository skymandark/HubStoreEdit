using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HubStore.Controllers
{
    [Authorize]
    public class DistrictsController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly ICityService _cityService;
        private readonly ICountryService _countryService;
        private readonly IMapper _mapper;
        private readonly IDistrictTruckService _districtTruckService;
        private readonly ITruckService _truckService;

        public DistrictsController(IDistrictService districtService,ICityService cityService, ICountryService countryService, IMapper mapper , IDistrictTruckService districtTruckService , ITruckService truckService ,IHttpContextAccessor httpContextAccessor)
        {
            _districtService = districtService;
            _cityService = cityService;
            _countryService = countryService;
            _mapper = mapper;
            _districtTruckService = districtTruckService;
            _truckService = truckService;
        }

       [AuthorizedAction]
        public IActionResult Index(int? id)
        {
            ViewBag.id = id;
            var userId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            return View();
        }

        public IActionResult IndexPartial(int? id)
        {
            ViewBag.id = id;
            return View();
        }

        [HttpPost]
        public IActionResult GetData(int? id)
        {
            // Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            // Loading.
            var data = _districtService.GetAll().AsQueryable().Select(a => new DistrictVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, CityId = a.CityId, CityName = a.City.Name_Arab,CountryId=a.City.Country.BaseId,CountryName=a.City.Country.Name_Arab }).AsQueryable();
            if (id != null)
                data = data.Where(a => a.BaseId == id);
            // Total record count.
            int totalRecords = data.Count();
            // Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Arab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Eng.ToLower().Contains(search.ToLower()) ||
                    p.CityName.ToLower().Contains(search.ToLower()) ||
                    p.CountryName.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        public IActionResult GetDataByCityId(int? id)
        {
            IQueryable<District> district = null;
            if (id == null)
                district = _districtService.GetAll().Select(a => new District { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            else
                district = _districtService.GetAll().Where(a => a.CityId == id).Select(a => new District { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            return Json(new { data = district.Select(a => new { Id = a.BaseId, Name = a.Name_Arab }).OrderBy(a => a.Name).ToList() });
        }

        private IQueryable<DistrictVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<DistrictVM> data)
        {
            // Initialization.
            try
            {
                // Sorting
                switch (order)
                {
                    case "0":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BaseId) : data.OrderBy(p => p.BaseId);
                        break;
                    case "1":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Name_Arab) : data.OrderBy(p => p.Name_Arab);
                        break;
                    case "2":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Name_Eng) : data.OrderBy(p => p.Name_Eng);
                        break;
                    case "3":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CityName) : data.OrderBy(p => p.CityName);
                        break;
                    case "4":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CountryName) : data.OrderBy(p => p.CountryName);
                        break;
                    default:
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BaseId) : data.OrderBy(p => p.BaseId);
                        break;
                }
            }
            catch (Exception ex)
            {
                return data;
            }
            return data;
        }

        public IActionResult Save(int id)
        {
            var model = _mapper.Map<District, DistrictVM>(_districtService.GetID(id));
            if (id == 0)
            {
                model = new DistrictVM();
                model.BaseId = 0;
                model.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.Cities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(new List<City>{ }, "BaseId", "Name_Arab");
                TempData["Action"] = "Create";

                //model.SelectedValues = _truckService.GetAll().Select(s => s.BaseId).ToList();

                model.AllValues = new SelectList(_truckService.GetAll().OrderBy(x => x.NameArab).ToList(), "BaseId", "NameArab", model.TruckId);
            }

            else

            {
                model.CountryId = _cityService.GetAll().FirstOrDefault(a => a.BaseId == model.CityId).CountryId;
                model.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CountryId);
                model.Cities=new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_cityService.GetAll().Where(a=>a.CountryId==model.CountryId).Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CityId);
                model.SelectedValues = _districtTruckService.GetAll().Where(a => a.DistrictId == id).Select(s => s.TruckId).ToList();

                model.AllValues = new SelectList(_truckService.GetAll().OrderBy(x => x.NameArab).ToList(), "BaseId", "NameArab", model.TruckId);
                TempData["Action"] = "Edit";
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(DistrictVM model)
        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _districtService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        _mapper.Map<DistrictVM, District>(model, oldmodel);
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");


                        _districtService.Update(oldmodel);


                        if (model.SelectedValues != null)
                        {
                            _districtTruckService.AddNewTruckToDistrict(model.SelectedValues, User.Identity.Name,


                                HttpContext.Connection.RemoteIpAddress.ToString(), oldmodel.BaseId);
                        }
                        message = " تم تعديل بيانات المنطقة " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {

                    //Create
                    var dbmodel = _mapper.Map<DistrictVM, District>(model); ;
                    dbmodel.BaseId = _districtService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    _districtService.Insert(dbmodel);

                    if (model.SelectedValues != null)
                    {
                        _districtTruckService.AddNewTruckToDistrict(model.SelectedValues, User.Identity.Name,
                            HttpContext.Connection.RemoteIpAddress.ToString(), dbmodel.BaseId);
                    }

                    message = " تم اضافة المنطقة " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }

            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _districtService.GetID(id);
            if (model != null)
            {
                try
                {
                    _districtService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذه المنطقة مربوط عليها بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }


        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_districtService.GetAll().AsQueryable().Select(a => new DistrictVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, CityId = a.CityId, CityName = a.City.Name_Arab, CountryId = a.City.Country.BaseId, CountryName = a.City.Country.Name_Arab, DocHeaderId = a.DocHeaderId, ActionDate = a.ActionDate, UserDesc = a.UserDesc, ActionType = a.ActionType, }).AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }


        public IActionResult AddTruckToDistrict(int id)
        {
            var model = new DistrictTruckVm();
            model.BaseId = id;

            model.SelectedValues = _districtTruckService.GetAll().Where(x => x.DistrictId == id).Select(s => s.TruckId).ToList();
            model.AllValues = new SelectList(_truckService.GetAll().OrderBy(x => x.NameArab).ToList(), "BaseId", "NameArab", model.TruckId);
            return View(model);

        }

        //[HttpPost]
        //public IActionResult AddTruckToDistrict(DistrictTruckVm districtTruckVm)
        //{
        //    var userName = User.Identity.Name;
        //    var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
        //    var model = _districtTruckService.AddNewTruckToDistrict(districtTruckVm, userName, ipAddress);

        //    return Json(new { success = model.Success, message = model.Message });
        //}
    }
}