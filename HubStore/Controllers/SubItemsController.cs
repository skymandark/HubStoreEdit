using System;
using System.Collections.Generic;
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
    public class SubItemsController : Controller
    {
        private readonly IRepository<SubItem> _repository;
        private readonly ISubItemService _subItemService;
        private readonly IMainItemService _mainItemService;
        private readonly IMapper _mapper;
        private readonly ISectionService _sectionService;
        private readonly ISectionMainItemsService _sectionMainItemsService;

        public SubItemsController(IRepository<SubItem> repository, ISubItemService subItemService, IMainItemService mainItemService, IMapper mapper, ISectionService sectionService, ISectionMainItemsService sectionMainItemsService)
        {
            _sectionMainItemsService = sectionMainItemsService;
            _repository = repository;
            _subItemService = subItemService;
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

        //public IActionResult Read(int pageSize, int skip)
        //{
        //    var data = _subItemService.GetSubItems().ToList();

        //    return Json(data);
        //}



        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_subItemService.GetSubItems().AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }


        public IActionResult GetSubItems()
        {
            var subItems = _subItemService.GetSubItems().ToList();
            return Json(new { data = subItems });
        }


        public IActionResult Save(int id)
        {
            var model = new SubItemVm()
            {
                SectionsList = _sectionService.GetAll().ToList(),
                MainItemList = new List<MainItem>(),
            SubItem = new SubItem(),
                SubItemList = _subItemService.GetAll().OrderBy(s => s.SubItemName).Select(s => s.SubItemName).Distinct().ToList()
            };

            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var subItem = _subItemService.GetAll().FirstOrDefault(x => x.BaseId == id);
                var subItemMapper = _mapper.Map<SubItem, SubItemVm>(subItem);
                subItemMapper.MainItemList = new List<MainItem>();
                subItemMapper.SectionsList = _sectionService.GetAll().ToList();
                subItemMapper.SubItem = subItem;
                subItemMapper.SubItemList = _subItemService.GetAll().OrderBy(s => s.SubItemName)
                    .Select(s => s.SubItemName).Distinct().ToList();

                return View(subItemMapper);
            }
        }

        [HttpPost]
        public IActionResult Save(SubItemVm subItemVm)
        {
            var userName = User.Identity.Name;
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var model = _subItemService.AddNewSubItem(subItemVm, userName, ipAddress);

            return Json(new { success = model.Success, message = model.Message });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var subItem = _subItemService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (subItem != null)
            {
                try
                {
                    _repository.Delete(subItem);
                    _repository.SaveChanges();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا مجموعة الصنف مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }


        public JsonResult GetMainItem(int sectionId)
        {
            var mainItemList = new List<MainItem>();
            mainItemList = _mainItemService.GetAll().AsQueryable().ToList();
            return Json(mainItemList);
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
            {
                var mainItemsSection = from sectionMainItem in _sectionMainItemsService.GetAll().AsQueryable().Where(x => x.SectionId == id)
                                       join mainItem in _mainItemService.GetAll().AsQueryable() on sectionMainItem.MainItemId equals mainItem.BaseId
                                       select mainItem;
                              mainItems = mainItemsSection.Select(a => new MainItem { BaseId = a.BaseId, MainItemName = a.MainItemName }).AsQueryable();

            }
            return Json(new { data = mainItems.Select(a => new { Id = a.BaseId, Name = a.MainItemName }).OrderBy(a => a.Name).ToList() });
        }

        public IActionResult GetDataByMainItemId(int? id)
        {
            IQueryable<SubItem> subItems = null;
            if (id == null)
                subItems = _subItemService.GetAll().Select(a => new SubItem() { BaseId = a.BaseId, SubItemName = a.SubItemName }).AsQueryable();
            else
                subItems = _subItemService.GetAll().Select(a => new SubItem() { BaseId = a.BaseId, SubItemName = a.SubItemName }).AsQueryable();
            return Json(new { data = subItems.Select(a => new { Id = a.BaseId, Name = a.SubItemName }).OrderBy(a => a.Name).ToList() });
        }

    }
}