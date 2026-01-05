using System.Linq;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HubStore.Controllers
{

    [Authorize]
    public class VendorsController : Controller
    {
        private readonly IVendorService _vendorService;
        private readonly ILogService _logService;
    
        public VendorsController(IVendorService vendorService, ILogService logService)
        {
            _logService = logService;
            _vendorService = vendorService;
        }


        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var data = _vendorService.GetAllVendors();
            // var res = CheckStockInsForPo(data);
            var result = DataSourceLoader.Load(data, loadOptions);
            return Json(result);
        }

        public IActionResult Save(int id)
        {
            var model = new VendorsVm();
            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var vendorInDb = _vendorService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                if (vendorInDb != null)
                {
                    model.BaseId = vendorInDb.BaseId;
                    model.NameArab = vendorInDb.NameArab;
                    model.NameEng = vendorInDb.NameEng;
                    model.VendorCode = vendorInDb.VendorCode;
                }

                return View(model);
            }
        }


        [HttpPost]
        public IActionResult Save(VendorsVm vendorsVm)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var model = _vendorService.AddNewVendor(vendorsVm, userName, ipAddress);
            return Json(new { success = model.Success, message = model.Message });
        }



        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _vendorService.DeleteVendor(id);
            return Json(new { success = model.Success, message = model.Message, itemId = model.BaseId });
        }
    }
}