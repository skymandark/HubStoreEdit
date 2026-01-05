using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HubStore.Controllers
{

    [Authorize]
    public class SectionTypesController : Controller
    {

        private readonly ISectionTypeService _sectionTypeService;
        public SectionTypesController(ISectionTypeService sectionTypeService)
        {
            _sectionTypeService = sectionTypeService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAllSectionTypes(DataSourceLoadOptions loadOptions, int ApproveDefId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_sectionTypeService.GetAllSectionTypes(), loadOptions);
            return Json(data);
        }

        public IActionResult Save(int id)
        {
            var model = new SectionTypeVm();
            if (id > 0)
            {
                model = _sectionTypeService.GetSectionTypeData(id);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(SectionTypeVm sectionType)
        {

            var successModel = new SuccessMessageDto();
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            try
            {
                successModel = _sectionTypeService.add_EditSectionType(sectionType, UserId, UserName, IPAddress);
            }
            catch (Exception e)
            {
                successModel.Success = false;
                successModel.Message = $"عفواً حدث خطأ {e?.Message} / {e.InnerException?.Message}";
            }
            return Json(new { success = successModel.Success, message = successModel.Message });

        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var successModel = new SuccessMessageDto();
            try
            {
                successModel = _sectionTypeService.DeleteSectionType(id);
            }

            catch (Exception e)
            {
                successModel.Success = false;
                successModel.Message = $"عفواً حدث خطأ {e?.Message} / {e.InnerException?.Message}";
            }
            return Json(new { success = successModel.Success, message = successModel.Message });
        }



    }
}
