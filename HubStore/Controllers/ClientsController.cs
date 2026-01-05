using System;
using System.Linq;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace HubStore.Controllers
{
    [Authorize]
    public class ClientsController : Controller
    {
        private readonly IClientService _clientService;
        private readonly IMapper _mapper;
        private readonly ICityService _cityService;
        private readonly IDistrictService _districtService;
        private readonly IDealerService _dealerService;
        private readonly IClientCategoryService _clientCategoryService;
        private readonly IContractTypeService _contractTypeService;
        private readonly IClientSuspendedDefService _clientSuspendedDefService;
        private readonly IContractDiscountTypeService _contractDiscountTypeService;
        private readonly IRepository<Client> _repository;
        private readonly IConfiguration _configuration;
        private readonly IClientSubCategoryService _clientSubCategoryService;
        private readonly ITrafficLineService _trafficLineService;
        private readonly IDatabaseTransaction _databaseTransaction;
        private readonly IClientNationalityService _clientNationalityService;

        public ClientsController(IClientService clientService, IMapper mapper, ICityService cityService, IDistrictService districtService, IDealerService dealerService, IClientCategoryService clientCategoryService, IContractTypeService contractTypeService, IClientSuspendedDefService clientSuspendedDefService, IContractDiscountTypeService contractDiscountTypeService, IRepository<Client> repository, IConfiguration configuration , IClientSubCategoryService clientSubCategoryService,ITrafficLineService trafficLineService,IDatabaseTransaction databaseTransaction,IClientNationalityService clientNationalityService)
        {
            _clientNationalityService = clientNationalityService;
            _trafficLineService = trafficLineService;
            _clientService = clientService;
            _mapper = mapper;
            _cityService = cityService;
            _districtService = districtService;
            _dealerService = dealerService;
            _clientCategoryService = clientCategoryService;
            _contractTypeService = contractTypeService;
            _clientSuspendedDefService = clientSuspendedDefService;
            _contractDiscountTypeService = contractDiscountTypeService;
            _repository = repository;
            _configuration = configuration;
            _clientSubCategoryService = clientSubCategoryService;
            _databaseTransaction = databaseTransaction;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            //};
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_clientService.GetClientsForIndex().AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }



        public IActionResult Save(int id)
        {
            //var accountList = _clientService.GetAccountNameDropDown();
            //var customerList = _clientService.GetEmployeeNameDropDown();

            var model = new ClientVm()
            {
                ContractStartDate = DateTime.Now,
                ContractEndDate = DateTime.Now,
                DistrictsList = _districtService.GetAll().ToList(),
                CityList = _cityService.GetAll().ToList(),
                DealerList = _dealerService.GetAll().ToList(),
                ClientCategoryList = _clientCategoryService.GetAll().ToList(),
                ClientSuspendedDefList = _clientSuspendedDefService.GetAll().ToList(),
                ContractDiscountTypeList = _contractDiscountTypeService.GetAll().ToList(),
                ContractTypeList = _contractTypeService.GetAll().ToList(),
                Client = new Client(),
                ClientStringList = _clientService.GetAll().OrderBy(s => s.NameArab).Select(s => s.NameArab).Distinct().ToList(),
                ClientSubCategoryList = _clientSubCategoryService.GetAll(),
                TrafficLines = _trafficLineService.GetAll().Select(x => new TrafficLineDto { BaseId = x.BaseId, NameArab = x.NameArab }).ToList(),
                ClientNationalities = _clientNationalityService.GetAll().ToList()
            };

            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var clientDb = _clientService.GetAll().FirstOrDefault(x => x.BaseId == id);
                var clientMapper = _mapper.Map<Client, ClientVm>(clientDb);
                clientMapper.DistrictsList = _districtService.GetAll().ToList();
                clientMapper.CityList = _cityService.GetAll().ToList();
                clientMapper.DealerList = _dealerService.GetAll().ToList();
                clientMapper.ClientCategoryList = _clientCategoryService.GetAll().ToList();
                clientMapper.ClientSuspendedDefList = _clientSuspendedDefService.GetAll().ToList();
                clientMapper.ContractDiscountTypeList = _contractDiscountTypeService.GetAll().ToList();
                clientMapper.ContractTypeList = _contractTypeService.GetAll().ToList();
                clientMapper.ClientList = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == id).ToList();
                clientMapper.Client = _clientService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                //clientMapper.AccountName = accountList.Where(x => x.BaseId == clientMapper.AccountId).Select(x => x.NameArab).FirstOrDefault();
                //clientMapper.SalesPerson = customerList.Where(x => x.BaseId == clientMapper.EmployeeId).Select(x => x.NameArab).FirstOrDefault();
                clientMapper.ClientSubCategoryList = _clientSubCategoryService.GetAll().Where(x=>x.ClientCategoryId == clientMapper.ClientCategoryId).ToList();
                clientMapper.TrafficLineId = _trafficLineService.GetAll().AsQueryable().Where(x => x.BaseId == clientDb.TrafficLineId).Select(x => x.BaseId).FirstOrDefault();
                clientMapper.TrafficLines = _trafficLineService.GetAll().Select(x => new TrafficLineDto { BaseId = x.BaseId, NameArab = x.NameArab }).ToList();
                clientMapper.ClientNationalities = _clientNationalityService.GetAll().ToList();
                clientMapper.ClientNationalityId = _clientNationalityService.GetAll().AsQueryable().Where(x => x.BaseId == clientDb.ClientNationalityId).Select(x => x.BaseId).FirstOrDefault();
                return View(clientMapper);
            }
        }

        [HttpPost]
        public IActionResult Save(ClientVm clientVm)
        {
            var UserName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            try
            {
                var model = _clientService.AddNewClient(clientVm, UserName, ipAddress);
                _databaseTransaction.Commit();
                return Json(new { success = model.Success, message = model.Message });
            }
            catch (Exception e)
            {
                _databaseTransaction.Rollback();
                return Json(new { success = false, message = "حدثت مشكلة لم يتم اضافة العميل" });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _clientService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (item != null)
            {
                try
                {
                    _clientService.Delete(item.BaseId);
                    _databaseTransaction.Commit();
                }
                catch (Exception e)
                {
                    _databaseTransaction.Rollback();
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا العميل مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }

        public IActionResult GetCityData(int? id)
        {
            IQueryable<City> cities = null;
            if (id == null)
                cities = _cityService.GetAll().Select(a => new City() { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            else
                cities = _cityService.GetAll().Where(a => a.BaseId == id).Select(a => new City() { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            return Json(new { data = cities.Select(a => new { Id = a.BaseId, Name = a.Name_Arab }).OrderBy(a => a.Name).ToList() });
        }

        public IActionResult GetDistrictByCityId(int? id)
        {
            IQueryable<District> districts = null;
            if (id == null)
                districts = _districtService.GetAll().Select(a => new District() { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            else
                districts = _districtService.GetAll().Where(a => a.CityId == id).Select(a => new District() { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            return Json(new { data = districts.Select(a => new { Id = a.BaseId, Name = a.Name_Arab }).OrderBy(a => a.Name).ToList() });
        }

        public IActionResult GetSubCategoryByCategoryId(int? id)
        {
            IQueryable<ClientSubCategory> subCategory = null;
            if (id == null)
                subCategory = _clientSubCategoryService.GetAll().Select(a => new ClientSubCategory() { BaseId = a.BaseId, NameArab = a.NameArab }).AsQueryable();
            else
                subCategory = _clientSubCategoryService.GetAll().Where(a => a.ClientCategoryId == id).Select(a => new ClientSubCategory() { BaseId = a.BaseId, NameArab = a.NameArab }).AsQueryable();
            return Json(new { data = subCategory.Select(a => new { Id = a.BaseId, Name = a.NameArab }).OrderBy(a => a.Name).ToList() });
        }


        public JsonResult GetClientName(string term)
        {
            var clientList = _clientService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return Json(clientList);
        }

        public JsonResult GetClientId(int term)
        {
            var clientList = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return Json(clientList);
        }

        public IActionResult GetAccountIdAutoComplete(decimal term)
        {
            var accountQuery = _clientService.GetAccountIdAutoComplete(term);
            return Json(accountQuery);
        }

        public IActionResult GetAccountNameAutoComplete(string term)
        {
            var accountQuery = _clientService.GetAccountNameAutoComplete(term);
            return Json(accountQuery);
        }



        public IActionResult GetEmployeeIdAutoComplete(long term)
        {
            var customerName = _clientService.GetEmployeeIdAutoComplete(term);
            return Json(customerName);
        }


        public IActionResult GetEmployeeNameAutoComplete(string term)
        {
            var customerQuery = _clientService.GetEmployeeNameAutoComplete(term);
            return Json(customerQuery);
        }
    }
}