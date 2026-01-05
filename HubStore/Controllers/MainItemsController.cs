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

namespace HubStore.Controllers
{

    [Authorize]
    public class MainItemsController : Controller
    {
        private readonly IRepository<MainItem> _repository;
        private readonly IMainItemService _mainItemService;
        private readonly IMapper _mapper;
        private readonly ISectionService _sectionService;

        public MainItemsController(IRepository<MainItem> repository , IMainItemService mainItemService , IMapper mapper , ISectionService sectionService)
        {
            _repository = repository;
            _mainItemService = mainItemService;
            _mapper = mapper;
            _sectionService = sectionService;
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

            var data = DataSourceLoader.Load(_mainItemService.GetMainItems().AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }




        public IActionResult GetMainItems()
        {
            var mainItems = _mainItemService.GetMainItems();
            return Json(new { data = mainItems });
        }

        public IActionResult Save(int id)
        {
            var model = new MainItemVm()
            {
                SectionList = _sectionService.GetAll().ToList(),
                MainItem = new MainItem(),
                MainItemList = _mainItemService.GetAll().OrderBy(s => s.MainItemName).Select(s => s.MainItemName).Distinct().ToList()
            };
            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var mainItem = _mainItemService.GetAll().FirstOrDefault(x => x.BaseId == id);
                var mainItemMapper = _mapper.Map<MainItem, MainItemVm>(mainItem);
                mainItemMapper.SectionList = _sectionService.GetAll().ToList();
                mainItemMapper.MainItem = mainItem;
                mainItemMapper.MainItemList = _mainItemService.GetAll().OrderBy(s => s.MainItemName)
                    .Select(s => s.MainItemName).Distinct().ToList();

                return View(mainItemMapper);
            }
        }

        [HttpPost]
        public IActionResult Save(MainItemVm mainItemVm)
        {
            var userName = User.Identity.Name;
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var model = _mainItemService.AddNewMainItem(mainItemVm, userName, ipAddress);

            return Json(new { success = model.Success, message = model.Message });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var mainItem = _mainItemService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (mainItem != null)
            {
                try
                {
                    _repository.Delete(mainItem);
                    _repository.SaveChanges();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا القسم الفرعى مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }

        public IActionResult GetDataOfSectionId(int? id)
        {
            IQueryable<Section> sections = null;
            if (id == null)
                sections = _sectionService.GetAll().Select(a => new Section() { BaseId = a.BaseId, SectionName = a.SectionName }).AsQueryable();
            else
                sections = _sectionService.GetAll().Where(a => a.BaseId == id).Select(a => new Section() { BaseId = a.BaseId, SectionName = a.SectionName }).AsQueryable();
            return Json(new { data = sections.Select(a => new { Id = a.BaseId, Name = a.SectionName }).OrderBy(a => a.Name).ToList() });
        }

        public IActionResult GetDataBySectionId(int? id)
        {
            IQueryable<MainItem> mainItems = null;
            if (id == null)
                mainItems = _mainItemService.GetAll().Select(a => new MainItem() { BaseId = a.BaseId, MainItemName = a.MainItemName }).AsQueryable();
            else
                mainItems = _mainItemService.GetAll().Select(a => new MainItem { BaseId = a.BaseId, MainItemName = a.MainItemName }).AsQueryable();
            return Json(new { data = mainItems.Select(a => new { Id = a.BaseId, Name = a.MainItemName }).OrderBy(a => a.Name).ToList() });
        }
    }
}