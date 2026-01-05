using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{

    [Authorize]
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;
        private readonly ISupplierCategoryService _supplierCategoryService;
        private readonly ISupplierContractInfoService _supplierContractInfoService;
        private readonly ICreditPaymentDefService _creditPaymentDefService;
        private readonly ITradePolicyService _tradePolicyService;
        private readonly ICountryService _countryService;
        private readonly ICityService _cityService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Supplier> _repository;
        private readonly IContactPersonTypeService _contactPersonTypeService;
        private readonly IGlService _glService;


        public SuppliersController(ISupplierService supplierService, ISupplierCategoryService supplierCategoryService, ISupplierContractInfoService supplierContractInfoService, ICreditPaymentDefService creditPaymentDefService, ITradePolicyService tradePolicyService, ICountryService countryService, ICityService cityService, IShipmentTypeService shipmentTypeService, IMapper mapper, IConfiguration configuration, IRepository<Supplier> repository, IContactPersonTypeService contactPersonTypeService, IGlService glService)
        {
            _contactPersonTypeService = contactPersonTypeService;
            _glService = glService;
            _supplierService = supplierService;
            _supplierCategoryService = supplierCategoryService;
            _supplierContractInfoService = supplierContractInfoService;
            _creditPaymentDefService = creditPaymentDefService;
            _tradePolicyService = tradePolicyService;
            _countryService = countryService;
            _cityService = cityService;
            _shipmentTypeService = shipmentTypeService;
            _mapper = mapper;
            _configuration = configuration;
            _repository = repository;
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
        [HttpPost]
        public IActionResult GetSupplieres(int? id)
        {
            //Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            //Loading.
            var data = _supplierService.GetAll().AsQueryable().Select(a => new SupplierVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, CountryId = a.CountryId, CountryName = a.Country.Name_Arab, CityId = a.CityId, CityName = a.City.Name_Arab, Address = a.Address, PostalCode = a.PostalCode, Phone = a.Phone, Fax = a.Fax, Website = a.Website, Email = a.Email, CompanyPerson = a.CompanyPerson, EmployeeId = a.EmployeeId, SupplierCategoryId = a.SupplierCategoryId, SupplierCategoryName = a.SupplierCategory.Name_Arab, TradePolicyId = a.TradePolicyId, TradePolicyName = a.TradePolicy.Name_Arab, Blocked = a.Blocked, AccountId = a.AccountId, CommercialReg = a.CommercialReg, TaxReg = a.TaxReg, VatIncluded = a.VatIncluded, CreditPaymentDefId = a.CreditPaymentDefId, CreditPaymentDefName = a.CreditPaymentDef.Name_Arab, InternationalSupplier = a.InternationalSupplier, Periority = a.Periority, SupplyPeriodDays = a.SupplyPeriodDays, ShipmentTypeId = a.ShipmentTypeId, Notes = a.Notes }).AsQueryable();
            if (id != null)
                data = data.Where(a => a.BaseId == id);
            //Total record count.
            int totalRecords = data.Count();
            //Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Arab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Eng.ToLower().Contains(search.ToLower()) ||
                    p.TradePolicyName.ToLower().Contains(search.ToLower()) ||
                    p.SupplierCategoryName.ToLower().Contains(search.ToLower()) ||
                    p.CountryName.ToLower().Contains(search.ToLower()) ||
                    p.CityName.ToLower().Contains(search.ToLower()) ||
                    p.Address.ToLower().Contains(search.ToLower()));
            }
            //Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            //Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        private IQueryable<SupplierVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<SupplierVM> data)
        {
            //Initialization.
            try
            {
                //Sorting
                switch (order)
                {
                    case "0":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BaseId) : data.OrderBy(p => p.BaseId);
                        break;
                    case "1":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Name_Arab) : data.OrderBy(p => p.Name_Arab);
                        break;
                    case "2":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Name_Eng) : data.OrderBy(p => p.Name_Eng);
                        break;
                    case "3":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.TradePolicyName) : data.OrderBy(p => p.TradePolicyName);
                        break;
                    case "4":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.SupplierCategoryName) : data.OrderBy(p => p.SupplierCategoryName);
                        break;
                    case "5":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CountryName) : data.OrderBy(p => p.CountryName);
                        break;
                    case "6":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CityName) : data.OrderBy(p => p.CityName);
                        break;
                    case "7":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Address) : data.OrderBy(p => p.Address);
                        break;
                    default:
                        //Setting.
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
            //var accountList = _supplierService.GetAccountNameDropDown();
            //var customerList = _supplierService.GetEmployeeNameDropDown();

            var model = _mapper.Map<Supplier, SupplierVM>(_supplierService.GetID(id));
            if (id == 0)
            {
                model = new SupplierVM();
                model.BaseId = 0;
                model.Countries = new SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.Cities = new SelectList(new List<City> { }, "BaseId", "Name_Arab");
                model.SupplierCategories = new SelectList(_supplierCategoryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.TradePolicies = new SelectList(_tradePolicyService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.CreditPaymentDefs = new SelectList(_creditPaymentDefService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab");
                model.ShipmentTypes = new SelectList(_shipmentTypeService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.NameArab }).ToList(), "BaseId", "Name_Arab");
                model.ContactPersonTypesList = new SelectList(_contactPersonTypeService.GetAll().Select(a => new { BaseId = a.BaseId, NameArab = a.NameArab }).ToList(), "BaseId", "NameArab");

                model.VatIncludedSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };
                model.InternationalSupplierSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="محلي",Value="false"},
                    new SelectListItem(){ Text="دولي",Value="true"},
                };
                model.BlockedSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };

                model.NoWithholdingTaxSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };
                TempData["Action"] = "Create";
            }
            else
            {
                model.CountryId = _cityService.GetAll().FirstOrDefault(a => a.BaseId == model.CityId).CountryId;
                model.Countries = new SelectList(_countryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CountryId);
                model.Cities = new SelectList(_cityService.GetAll().Where(a => a.CountryId == model.CountryId).Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CityId);
                model.SupplierCategories = new SelectList(_supplierCategoryService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.SupplierCategoryId);
                model.TradePolicies = new SelectList(_tradePolicyService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.TradePolicyId);
                model.CreditPaymentDefs = new SelectList(_creditPaymentDefService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).ToList(), "BaseId", "Name_Arab", model.CreditPaymentDefId);
                model.ShipmentTypes = new SelectList(_shipmentTypeService.GetAll().Select(a => new { BaseId = a.BaseId, Name_Arab = a.NameArab }).ToList(), "BaseId", "Name_Arab", model.ShipmentTypeId);
                model.ContactPersonTypesList = new SelectList(_contactPersonTypeService.GetAll().Select(a => new { BaseId = a.BaseId, NameArab = a.NameArab }).ToList(), "BaseId", "NameArab");

                model.VatIncludedSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };
                model.InternationalSupplierSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="محلي",Value="false"},
                    new SelectListItem(){ Text="دولي",Value="true"},
                };
                model.BlockedSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };
                model.NoWithholdingTaxSelect = new List<SelectListItem>()
                {
                    new SelectListItem(){ Text="لا",Value="false"},
                    new SelectListItem(){ Text="نعم",Value="true"},
                };
                TempData["Action"] = "Edit";

                //model.AccountName = accountList.Where(x => x.BaseId == model.AccountId).Select(x => x.NameArab).FirstOrDefault();
                //model.EmployeeName = customerList.Where(x => x.BaseId == model.EmployeeId).Select(x => x.NameArab).FirstOrDefault();


            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(SupplierVM model)
        {
            bool status = false;
            string message = null;
            string className = null;
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _supplierService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        _mapper.Map<SupplierVM, Supplier>(model, oldmodel);
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        _supplierService.Update(oldmodel);
                        //_glService.SupplierAccountOperation(userName, ipAddress, oldmodel.BaseId, oldmodel.Name_Arab, oldmodel.Name_Eng, true);

                        message = " تم تعديل بيانات المورد " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = _mapper.Map<SupplierVM, Supplier>(model);
                    dbmodel.BaseId = _supplierService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    _supplierService.Insert(dbmodel);
                    //_glService.SupplierAccountOperation(userName, ipAddress, dbmodel.BaseId, dbmodel.Name_Arab, dbmodel.Name_Eng, false);
                    message = " تم اضافة المورد " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _supplierService.GetID(id);
            if (model != null)
            {
                try
                {
                    _supplierService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا المورد مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }
        /*******************************************SupplierContractInfo**************************************************/
        public IActionResult SupplierContractInfoIndex(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");

            ViewBag.id = id;

            var userCanDo = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View(userCanDo);
        }

        [HttpPost]
        public IActionResult GetSupplierContractInfo(int? id)
        {
            //Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            //Loading.
            var data = _supplierContractInfoService.GetAll().AsQueryable().Select(a => new SupplierContractInfoVM { BaseId = a.BaseId, SupplierId = a.SupplierId, Email = a.Email, Fax = a.Fax, Name_Arab = a.Name_Arab, Notes = a.Notes, Phone = a.Phone }).AsQueryable();
            if (id != null)
                data = data.Where(a => a.SupplierId == id);
            //Total record count.
            int totalRecords = data.Count();
            //Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Arab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Phone.ToLower().Contains(search.ToLower()) ||
                    p.Fax.ToLower().Contains(search.ToLower()) ||
                    p.Email.ToLower().Contains(search.ToLower()));
            }
            //Sorting.
            data = SortByColumnWithOrderSupplierContractInfo(order, orderDir, data);
            int recFilter = data.Count();
            //Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        private IQueryable<SupplierContractInfoVM> SortByColumnWithOrderSupplierContractInfo(string order, string orderDir, IQueryable<SupplierContractInfoVM> data)
        {
            //Initialization.
            try
            {
                //Sorting
                switch (order)
                {
                    case "0":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BaseId) : data.OrderBy(p => p.BaseId);
                        break;
                    case "1":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Name_Arab) : data.OrderBy(p => p.Name_Arab);
                        break;
                    case "2":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Phone) : data.OrderBy(p => p.Phone);
                        break;
                    case "3":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Fax) : data.OrderBy(p => p.Fax);
                        break;
                    case "4":
                        //Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Email) : data.OrderBy(p => p.Email);
                        break;
                    default:
                        //Setting.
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

        public IActionResult SaveSupplierContractInfo(int id, int SupplierId)
        {
            var model = _supplierContractInfoService.GetID(id);
            if (id == 0)
            {
                model = new SupplierContractInfo() { SupplierId = SupplierId, BaseId = 0 };
            }
            else
            {
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult SaveSupplierContractInfo(SupplierContractInfo model)

        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _supplierContractInfoService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        oldmodel.Email = model.Email; oldmodel.Fax = model.Fax; oldmodel.Name_Arab = model.Name_Arab; oldmodel.Notes = model.Notes; oldmodel.Phone = model.Phone;
                        _supplierContractInfoService.Update(oldmodel);
                        message = " تم تعديل بيانات جهة الاتصال " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = new SupplierContractInfo();
                    dbmodel.BaseId = _supplierContractInfoService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    dbmodel.Email = model.Email; dbmodel.Fax = model.Fax; dbmodel.Name_Arab = model.Name_Arab; dbmodel.Notes = model.Notes; dbmodel.Phone = model.Phone; dbmodel.SupplierId = model.SupplierId;
                    _supplierContractInfoService.Insert(dbmodel);
                    message = " تم اضافة جهة الإتصال " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult DeleteSupplierContractInfo(int id)
        {
            var model = _supplierContractInfoService.GetID(id);
            if (model != null) _supplierContractInfoService.Delete(model.BaseId);
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }
        public IActionResult Read(int pageSize, int skip)
        {
            var data = _supplierService.GetAll().AsQueryable().Select(a => new SupplierVM
            {
                BaseId = a.BaseId,
                Name_Arab = a.Name_Arab,
                Name_Eng = a.Name_Eng,
                CountryId = a.CountryId,
                CountryName = a.Country.Name_Arab,
                CityId = a.CityId,
                CityName = a.City.Name_Arab,
                Address = a.Address,
                PostalCode = a.PostalCode,
                Phone = a.Phone,
                Fax = a.Fax,
                Website = a.Website,
                Email = a.Email,
                CompanyPerson = a.CompanyPerson,
                EmployeeId = a.EmployeeId,
                SupplierCategoryId = a.SupplierCategoryId,
                SupplierCategoryName = a.SupplierCategory.Name_Arab,
                TradePolicyId = a.TradePolicyId,
                TradePolicyName = a.TradePolicy.Name_Arab,
                Blocked = a.Blocked,
                AccountId = a.AccountId,
                CommercialReg = a.CommercialReg,
                TaxReg = a.TaxReg,
                VatIncluded = a.VatIncluded,
                CreditPaymentDefId = a.CreditPaymentDefId,
                CreditPaymentDefName = a.CreditPaymentDef.Name_Arab,
                InternationalSupplier = a.InternationalSupplier,
                Periority = a.Periority,
                SupplyPeriodDays = a.SupplyPeriodDays,
                ShipmentTypeId = a.ShipmentTypeId,
                Notes = a.Notes,
                SupplierClaimDay = a.SupplierClaimDay,
                Target = a.Target,
                PaymentPeriod = a.PaymentPeriod
            }).AsQueryable();
            return Json(data);
        }



        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_supplierService.GetAll().AsQueryable().Select(a => new SupplierVM
            {
                BaseId = a.BaseId,
                Name_Arab = a.Name_Arab,
                Name_Eng = a.Name_Eng,
                CountryId = a.CountryId,
                CountryName = a.Country.Name_Arab,
                CityId = a.CityId,
                CityName = a.City.Name_Arab,
                Address = a.Address,
                PostalCode = a.PostalCode,
                Phone = a.Phone,
                Fax = a.Fax,
                Website = a.Website,
                Email = a.Email,
                CompanyPerson = a.CompanyPerson,
                EmployeeId = a.EmployeeId,
                SupplierCategoryId = a.SupplierCategoryId,
                SupplierCategoryName = a.SupplierCategory.Name_Arab,
                TradePolicyId = a.TradePolicyId,
                TradePolicyName = a.TradePolicy.Name_Arab,
                Blocked = a.Blocked,
                AccountId = a.AccountId,
                CommercialReg = a.CommercialReg,
                TaxReg = a.TaxReg,
                VatIncluded = a.VatIncluded,
                CreditPaymentDefId = a.CreditPaymentDefId,
                CreditPaymentDefName = a.CreditPaymentDef.Name_Arab,
                InternationalSupplier = a.InternationalSupplier,
                Periority = a.Periority,
                SupplyPeriodDays = a.SupplyPeriodDays,
                ShipmentTypeId = a.ShipmentTypeId,
                Notes = a.Notes,
                SupplierClaimDay = a.SupplierClaimDay,
                Target = a.Target,
                PaymentPeriod = a.PaymentPeriod
            }).AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }

        public IActionResult ReadContactInfo(DataSourceLoadOptions loadOptions, int id)
        {
            var data = _supplierContractInfoService.GetAll().AsQueryable().Where(a => a.SupplierId == id).Select(a => new SupplierContractInfoVM { BaseId = a.BaseId, SupplierId = a.SupplierId, Email = a.Email, Fax = a.Fax, Name_Arab = a.Name_Arab, Notes = a.Notes, Phone = a.Phone }).AsQueryable();

            var dataS = DataSourceLoader.Load(data, loadOptions);

            return Json(dataS);
        }


        public IActionResult GetAccountIdAutoComplete(decimal term)
        {
            var accountQuery = _supplierService.GetAccountIdAutoComplete(term);
            return Json(accountQuery);
        }

        public IActionResult GetAccountNameAutoComplete(string term)
        {
            var accountQuery = _supplierService.GetAccountNameAutoComplete(term);
            return Json(accountQuery);
        }


        public IActionResult GetEmployeeIdAutoComplete(long term)
        {
            var customerName = _supplierService.GetEmployeeIdAutoComplete(term);
            return Json(customerName);
        }


        public IActionResult GetEmployeeNameAutoComplete(string term)
        {
            var customerQuery = _supplierService.GetEmployeeNameAutoComplete(term);
            return Json(customerQuery);
        }


        public IActionResult SupplierPrices(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");

            var model = new PurchaseOrderReport();
            model.UserCanDoDto = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View();
        }

        [HttpPost]
        public IActionResult SupplierPrices(SupplierItemPriceDto supplierItemPriceDto)
        {
            return View();
        }

        //public IActionResult ReadSupplierPrices(DataSourceLoadOptions loadOptions)
        //{
        //    var data = DataSourceLoader.Load(_purchaseOrderHeaderService.GetPurchaseOrderDetail().OrderByDescending(x => x.BaseId), loadOptions);
        //    return Json(data);
        //}

    }
}