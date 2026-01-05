using System;
using System.Linq;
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
    public class SectionsController : Controller
    {
        private readonly ISectionService _sectionService;
        private readonly ISectionTypeService _sectionTypeService;

        public SectionsController(ISectionService sectionService, ISectionTypeService sectionTypeService)
        {
            _sectionService = sectionService;
            _sectionTypeService = sectionTypeService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            //var userCanDo = new UserCanDoDto()
            //{
            //    /*ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)*/  // User Can Export Excel
            //};
            return View();
        }


        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_sectionService.GetSections().AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }



        public IActionResult GetSections()
        {
            var sections = _sectionService.GetSections().ToList();
            return Json(new { data = sections });
        }

        public IActionResult Save(int id)
        {
            var model = new SectionVm();
            model.SectionList = _sectionTypeService.GetAll().ToList();
            model.SectionType = new SectionType();
            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var data = _sectionService.GetAll().FirstOrDefault(x => x.BaseId == id);

                if (data != null)
                {
                    model.BaseId = data.BaseId;
                    model.SectionName = data.SectionName;
                    model.SectionDescription = data.SectionDescription;
                    model.SectionTypeId = data.SectionTypeId;
                    model.SectionType = _sectionTypeService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == data.SectionTypeId);
                }
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Save(SectionVm sectionVm)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var model = _sectionService.AddNewSection(sectionVm, userName, ipAddress);

            return Json(new { success = model.Success, message = model.Message });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var section = _sectionService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (section != null)
            {
                try
                {
                    _sectionService.Delete(section.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا القسم الرئيسي مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }
    }
}