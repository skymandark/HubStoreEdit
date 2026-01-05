using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly IBranchContractInfoService _branchContractInfoService;
        private readonly IBranchTypeService _branchTypeService;
        private readonly ICountryService _countryService;
        private readonly ICityService _cityService;
        private readonly IDistrictService _districtService;
        private readonly IMapper _mapper;
        private readonly IGlService _glService;

        public BranchesController(IBranchService branchService, IBranchContractInfoService branchContractInfoService, IBranchTypeService branchTypeService, ICountryService countryService, ICityService cityService, IDistrictService districtService, IMapper mapper, IGlService glService)
        {
            _branchService = branchService;
            _branchContractInfoService = branchContractInfoService;
            _branchTypeService = branchTypeService;
            _countryService = countryService;
            _cityService = cityService;
            _districtService = districtService;
            _mapper = mapper;
            _glService = glService;
        }

        [AuthorizedAction]
        public IActionResult Index(int? id)
        {
            ViewBag.id = id;
            var UserId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            return View();
        }
        [HttpPost]
        public IActionResult GetBranches(int? id)
        {
            // Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            // Loading.
            var data = _branchService.GetAll().AsQueryable().Select(a => new BranchVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, BranchTypeId = a.BranchTypeId, BranchTypeName = a.BranchType.Name_Arab, CountryName = a.City.Country.Name_Arab, CountryId = a.City.Country.BaseId, CityId = a.CityId, CityName = a.City.Name_Arab, DistrictId = a.DistrictId, DistrictName = a.District.Name_Arab, Address = a.Address, Email = a.Email, Gmap = a.Gmap, Lat = a.Lat, Long = a.Long, Phone = a.Phone, Notes = a.Notes }).AsQueryable();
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
                    p.BranchTypeName.ToLower().Contains(search.ToLower()) ||
                    p.CityName.ToLower().Contains(search.ToLower()) ||
                    p.DistrictName.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        private IQueryable<BranchVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<BranchVM> data)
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
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BranchTypeName) : data.OrderBy(p => p.BranchTypeName);
                        break;
                    case "4":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CityName) : data.OrderBy(p => p.CityName);
                        break;
                    case "5":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.DistrictName) : data.OrderBy(p => p.DistrictName);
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
            var model = _mapper.Map<Branch, BranchVM>(_branchService.GetID(id));
            if (id == 0)
            {
                model = new BranchVM();
                model.BaseId = 0;
                model.BranchTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_branchTypeService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                TempData["Action"] = "Create";
                model.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.Cities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(new List<City> { }, "BaseId", "Name_Arab");
                model.Districts = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(new List<District> { }, "BaseId", "Name_Arab");
            }
            else
            {
                model.CountryId = _cityService.GetAll().FirstOrDefault(a => a.BaseId == model.CityId).CountryId;
                model.BranchTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_branchTypeService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.BranchTypeId);
                model.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CountryId);
                model.Cities = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_cityService.GetAll().Where(a => a.CountryId == model.CountryId).Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CityId);
                model.Districts = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_districtService.GetAll().Where(a => a.CityId == model.CityId).Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.DistrictId);
                TempData["Action"] = "Edit";
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(BranchVM model)
        {
            bool status = false;
            string message = null;
            string className = null;
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            model.BranchTypeId = 1;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _branchService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        _mapper.Map<BranchVM, Branch>(model, oldmodel);
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        _branchService.Update(oldmodel);
                        message = " تم تعديل بيانات المخزن " + model.Name_Arab + " بنجاح ";
                        className = "info";

                        //_glService.ComposeAccountIdForBranch(oldmodel.BaseId, SectionTypeGl.PaymentTypeGlList, PaymentTypeGl.PaymentTypeGlList, userName, ipAddress, oldmodel.Name_Arab, oldmodel.Name_Eng, false);
                    }
                }
                else
                {
                    //Create
                    var dbmodel = _mapper.Map<BranchVM, Branch>(model);
                    dbmodel.BaseId = _branchService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    dbmodel.Hide = false;
                    _branchService.Insert(dbmodel);
                    message = " تم إضافة المخزن " + model.Name_Arab + " بنجاح ";
                    className = "success";  

                    //_glService.ComposeAccountIdForBranch(dbmodel.BaseId, SectionTypeGl.PaymentTypeGlList, PaymentTypeGl.PaymentTypeGlList, userName, ipAddress, dbmodel.Name_Arab, dbmodel.Name_Eng, false);
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _branchService.GetID(id);
            if (model != null)
            {
                try
                {
                    _branchService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا المخزن مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم حذف المخزن بنجاح" });
        }
        /*******************************************BranchContractInfo**************************************************/
        public IActionResult BranchContractInfoIndex(int? id)
        {
            ViewBag.id = id;

            var userId = HttpContext.Session.GetString("UserId");
            var userCanDo = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View(userCanDo);
        }
        [HttpPost]
        public IActionResult GetBranchContractInfo(int? id)
        {
            // Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            // Loading.
            var data = _branchContractInfoService.GetAll().AsQueryable().Select(a => new BranchContractInfoVM { BaseId = a.BaseId, BranchId = a.BranchId, Email = a.Email, EmployeeId = a.EmployeeId, Fax = a.Fax, Name_Arab = a.Name_Arab, Notes = a.Notes, Phone = a.Phone }).AsQueryable();
            if (id != null)
                data = data.Where(a => a.BranchId == id);
            // Total record count.
            int totalRecords = data.Count();
            // Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Arab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Phone.ToLower().Contains(search.ToLower()) ||
                    p.Fax.ToLower().Contains(search.ToLower()) ||
                    p.Email.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrderBranchContractInfo(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        private IQueryable<BranchContractInfoVM> SortByColumnWithOrderBranchContractInfo(string order, string orderDir, IQueryable<BranchContractInfoVM> data)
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
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Phone) : data.OrderBy(p => p.Phone);
                        break;
                    case "3":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Fax) : data.OrderBy(p => p.Fax);
                        break;
                    case "4":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Email) : data.OrderBy(p => p.Email);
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

        public IActionResult SaveBranchContractInfo(int id, int BranchId)
        {
            var model = _branchContractInfoService.GetID(id);
            if (id == 0)
            {
                model = new BranchContractInfo() { BranchId = BranchId, BaseId = 0 };
            }
            else
            {
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult SaveBranchContractInfo(BranchContractInfo model)

        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _branchContractInfoService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        oldmodel.Email = model.Email; oldmodel.EmployeeId = model.EmployeeId; oldmodel.Fax = model.Fax; oldmodel.Name_Arab = model.Name_Arab; oldmodel.Notes = model.Notes; oldmodel.Phone = model.Phone;
                        _branchContractInfoService.Update(oldmodel);
                        message = " تم تعديل بيانات جهة الاتصال " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = new BranchContractInfo();
                    dbmodel.BaseId = _branchContractInfoService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    dbmodel.Email = model.Email; dbmodel.EmployeeId = model.EmployeeId; dbmodel.Fax = model.Fax; dbmodel.Name_Arab = model.Name_Arab; dbmodel.Notes = model.Notes; dbmodel.Phone = model.Phone; dbmodel.BranchId = model.BranchId;
                    _branchContractInfoService.Insert(dbmodel);
                    message = " تم إضافة جهة الإتصال " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult DeleteBranchContractInfo(int id)
        {
            var model = _branchContractInfoService.GetID(id);
            if (model != null) _branchContractInfoService.Delete(model.BaseId);
            return Json(new { success = true, message = "تم حذف جهة الإتصال بنجاح" });
        }
        public IActionResult Read(int pageSize, int skip)
        {
            var data = _branchService.GetAll().AsQueryable().Select(a => new BranchVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, BranchTypeId = a.BranchTypeId, BranchTypeName = a.BranchType.Name_Arab, CountryName = a.City.Country.Name_Arab, CountryId = a.City.Country.BaseId, CityId = a.CityId, CityName = a.City.Name_Arab, DistrictId = a.DistrictId, DistrictName = a.District.Name_Arab, Address = a.Address, Email = a.Email, Gmap = a.Gmap, Lat = a.Lat, Long = a.Long, Phone = a.Phone, Notes = a.Notes, NoReplenishment = a.NoReplenishment, DeliveryHour = a.DeliveryHour }).AsQueryable();
            return Json(data);
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_branchService.GetAll().AsQueryable().Select(a => new BranchVM
            {
                BaseId = a.BaseId,
                Name_Arab = a.Name_Arab,
                Name_Eng = a.Name_Eng,
                BranchTypeId = a.BranchTypeId,
                BranchTypeName = a.BranchType.Name_Arab,
                CountryName = a.City.Country.Name_Arab,
                CountryId = a.City.Country.BaseId,
                CityId = a.CityId,
                CityName = a.City.Name_Arab,
                DistrictId = a.DistrictId,
                DistrictName = a.District.Name_Arab,
                Address = a.Address,
                Email = a.Email,
                Gmap = a.Gmap,
                Lat = a.Lat,
                Long = a.Long,
                Phone = a.Phone,
                Notes = a.Notes,
                NoReplenishment = a.NoReplenishment,
                DeliveryHour = a.DeliveryHour
            }).AsQueryable(), loadOptions);
            return Json(data);
        }



        public IActionResult ReadContactInfo(int id)
        {
            var data = _branchContractInfoService.GetAll().AsQueryable().Where(a => a.BranchId == id).Select(a => new BranchContractInfoVM { BaseId = a.BaseId, BranchId = a.BranchId, Email = a.Email, EmployeeId = a.EmployeeId, Fax = a.Fax, Name_Arab = a.Name_Arab, Notes = a.Notes, Phone = a.Phone }).AsQueryable();
            return Json(data);
        }
    }
}