using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class ShippmentTypesController : Controller
    {
        private readonly IShipmentTypeService _shipmentTypeService;

        public ShippmentTypesController(IShipmentTypeService shipmentTypeService)
        {
            _shipmentTypeService = shipmentTypeService;
        }

        [AuthorizedAction]
        public IActionResult Index(int? id)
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
        public IActionResult GetTypes(int? id)
        {
            // Initialization.
            string search = HttpContext.Request.Form["search[value]"][0];
            string draw = HttpContext.Request.Form["draw"][0];
            string order = HttpContext.Request.Form["order[0][column]"][0];
            string orderDir = HttpContext.Request.Form["order[0][dir]"][0];
            int startRec = Convert.ToInt32(HttpContext.Request.Form["start"][0]);
            int pageSize = Convert.ToInt32(HttpContext.Request.Form["length"][0]);
            // Loading.
            var data = _shipmentTypeService.GetAll().Select(a => new ShippmentTypeVM { BaseId = a.BaseId, NameArab=a.NameArab,NameEng=a.NameEng, Notes = a.Notes }).AsQueryable();
            if (id != null)
                data = data.Where(a => a.BaseId == id);
            // Total record count.
            int totalRecords = data.Count();
            // Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.NameArab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.NameEng.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        public IActionResult GetData(int? id)
        {
            IQueryable<ShipmentType> types = null;
            if (id == null)
                types = _shipmentTypeService.GetAll().Select(a => new ShipmentType { BaseId = a.BaseId, NameArab = a.NameArab }).AsQueryable();
            else
                types = _shipmentTypeService.GetAll().Where(a => a.BaseId == id).Select(a => new ShipmentType { BaseId = a.BaseId, NameArab = a.NameArab }).AsQueryable();
            return Json(new { data = types.Select(a => new { Id = a.BaseId, Name = a.NameArab }).OrderBy(a => a.Name).ToList() });
        }

        private IQueryable<ShippmentTypeVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<ShippmentTypeVM> data)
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
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.NameArab) : data.OrderBy(p => p.NameArab);
                        break;
                    case "2":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.NameEng) : data.OrderBy(p => p.NameEng);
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
            var model = _shipmentTypeService.GetID(id);
            if (id == 0)
            {
                model = new ShipmentType();
                TempData["Action"] = "Create";
            }
            else
            {
                TempData["Action"] = "Edit";
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(ShipmentType model)
        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _shipmentTypeService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        oldmodel.NameArab = model.NameArab; oldmodel.NameEng = model.NameEng; oldmodel.Notes = model.Notes;
                        _shipmentTypeService.Update(oldmodel);
                        message = " تم تعديل بيانات النوع " + model.NameArab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = model;
                    dbmodel.BaseId = _shipmentTypeService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    _shipmentTypeService.Insert(dbmodel);
                    message = " تم اضافة النوع " + model.NameArab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _shipmentTypeService.GetID(id);
            if (model != null)
            {
                try
                {
                    _shipmentTypeService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا النوع مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }




        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_shipmentTypeService.GetAll().AsQueryable().Select(a => new ShippmentTypeVM { BaseId = a.BaseId, NameArab = a.NameArab, NameEng = a.NameEng, Notes = a.Notes }), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }
    }
}