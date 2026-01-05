using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;

using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using HubStore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static HubStore.Helpers.Helpers;

namespace MedicalStore.Controllers
{
    [Authorize]
    public class SupplierCategoriesController : Controller
    {
        private readonly ISupplierCategoryService _supplierCategoryService;
        private readonly IMapper _mapper;

        public SupplierCategoriesController(ISupplierCategoryService supplierCategoryService, IMapper mapper)
        {
            _supplierCategoryService = supplierCategoryService;
            _mapper = mapper;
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
            var data = _supplierCategoryService.GetAll().AsQueryable().Select(a => new SupplierCategoryVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, Notes = a.Notes }).AsQueryable();

            if (id != null)
                data = data.Where(a => a.BaseId == id);
            // Total record count.
            int totalRecords = data.Count();
            // Apply search
            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p => p.BaseId.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Arab.ToString().ToLower().Contains(search.ToLower()) ||
                    p.Name_Eng.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        public IActionResult GetDataJson(int? id)
        {
            IQueryable<SupplierCategoryVM> data = null;
            if (id == null)
                data = _supplierCategoryService.GetAll().Select(a => new SupplierCategoryVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            else
                data = _supplierCategoryService.GetAll().Where(a => a.BaseId == id).Select(a => new SupplierCategoryVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            return Json(new { data = data.Select(a => new { Id = a.BaseId, Name = a.Name_Arab }).OrderBy(a => a.Name).ToList() });
        }

        private IQueryable<SupplierCategoryVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<SupplierCategoryVM> data)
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
            var model = _supplierCategoryService.GetID(id);
            if (id == 0)
            {
                model = new SupplierCategory();
                model.BaseId = 0;
                TempData["Action"] = "Create";
            }
            else
            {
                TempData["Action"] = "Edit";
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(SupplierCategory model)
        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _supplierCategoryService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        oldmodel.Name_Arab = model.Name_Arab; oldmodel.Name_Eng = model.Name_Eng; oldmodel.Notes = model.Notes;
                        _supplierCategoryService.Update(oldmodel);
                        message = " تم تعديل بيانات النوع " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = new SupplierCategory();
                    dbmodel.BaseId = _supplierCategoryService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false; dbmodel.Name_Arab = model.Name_Arab; dbmodel.Name_Eng = model.Name_Eng; dbmodel.Notes = model.Notes;
                    _supplierCategoryService.Insert(dbmodel);
                    message = " تم اضافة النوع " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _supplierCategoryService.GetID(id);
            if (model != null)
            {
                try
                {
                    _supplierCategoryService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return Json(new { success = false, message = "هذا النوع من الموردين مربوط عليه بيانات أخري" });
                }
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }


        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_supplierCategoryService.GetAll().AsQueryable().Select(a => new SupplierCategoryVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, Notes = a.Notes }).AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }

    }
}