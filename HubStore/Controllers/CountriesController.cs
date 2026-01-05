using System;
using System.Linq;
using System.Threading;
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
    public class CountriesController : Controller
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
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

        public IActionResult IndexPartial(int? id)
        {
            ViewBag.id = id;
            return View();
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
            var data = _countryService.GetAll().Select(a => new CountryVM { BaseId = a.BaseId, Name_Arab = a.Name_Arab, Name_Eng = a.Name_Eng, ZipCode = a.ZipCode, ShortEngName = a.ShortEngName }).AsQueryable();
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
                    p.ZipCode.ToLower().Contains(search.ToLower()) ||
                    p.ShortEngName.ToLower().Contains(search.ToLower()));
            }
            // Sorting.
            data = SortByColumnWithOrder(order, orderDir, data);
            int recFilter = data.Count();
            // Apply pagination.
            data = data.Skip(startRec).Take(pageSize);
            return Json(new { data = data.ToList(), draw = Convert.ToInt32(draw), recordsTotal = totalRecords, recordsFiltered = recFilter });
        }

        //public IActionResult GetAllData([DataSourceRequest] DataSourceRequest request)
        //{
        //    var query = _countryService.GetAll().ToDataSourceResult(request);
        //    //var total = query.Count();
        //    //data = query.Skip(skip).Take(pageSize).ToList();


        //    return Json(new { data = query });
        //}


        //public ActionResult Read(int take, int skip, IEnumerable<Sort> sort, Kendo.DynamicLinq.Filter filter)
        //{
        //    var result = northwind.Products
        //            .OrderBy(p => p.ProductID) // EF requires ordered IQueryable in order to do paging
        //            // Use a view model to avoid serializing internal Entity Framework properties as JSON
        //            .Select(p => new ProductViewModel
        //            {
        //                ProductID = p.ProductID,
        //                ProductName = p.ProductName,
        //                UnitPrice = p.UnitPrice,
        //                UnitsInStock = p.UnitsInStock,
        //                Discontinued = p.Discontinued
        //            })
        //            .ToDataSourceResult(take, skip, sort, filter);

        //        return Json(result);
        //}

        public IActionResult GetDataByCountryId(int? id)
        {
            IQueryable<Country> countries = null;
            if (id == null)
                countries = _countryService.GetAll().Select(a => new Country { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            else
                countries = _countryService.GetAll().Where(a => a.BaseId == id).Select(a => new Country { BaseId = a.BaseId, Name_Arab = a.Name_Arab }).AsQueryable();
            return Json(new { data = countries.Select(a => new { Id = a.BaseId, Name = a.Name_Arab }).OrderBy(a => a.Name).ToList() });
        }

        private IQueryable<CountryVM> SortByColumnWithOrder(string order, string orderDir, IQueryable<CountryVM> data)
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
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.ZipCode) : data.OrderBy(p => p.ZipCode);
                        break;
                    case "4":
                        // Setting.
                        data = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.ShortEngName) : data.OrderBy(p => p.ShortEngName);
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
            var model = _countryService.GetID(id);
            if (id == 0)
            {
                model = new Country();
                TempData["Action"] = "Create";
            }
            else
            {
                TempData["Action"] = "Edit";
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Save(Country model)
        {
            bool status = false;
            string message = null;
            string className = null;
            if (ModelState.IsValid)
            {
                if (model.BaseId > 0)
                {
                    //Edit
                    var oldmodel = _countryService.GetID(model.BaseId);
                    if (oldmodel != null)
                    {
                        oldmodel.ActionType = "U";
                        oldmodel.ActionDate = DateTime.Now;
                        oldmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                        oldmodel.Name_Arab = model.Name_Arab; oldmodel.Name_Eng = model.Name_Eng; oldmodel.ZipCode = model.ZipCode; oldmodel.ShortEngName = model.ShortEngName; oldmodel.Notes = model.Notes;
                        _countryService.Update(oldmodel);
                        message = " تم تعديل بيانات الدولة " + model.Name_Arab + " بنجاح ";
                        className = "info";
                    }
                }
                else
                {
                    //Create
                    var dbmodel = model;
                    dbmodel.BaseId = _countryService.GetMaxId();
                    dbmodel.ActionType = "I";
                    dbmodel.ActionDate = DateTime.Now;
                    dbmodel.UserDesc = String.Concat("User=", User.Identity.Name, ";", "IPAddress=", HttpContext.Connection.RemoteIpAddress.ToString(), ";");
                    dbmodel.Hide = false;
                    _countryService.Insert(dbmodel);
                    message = " تم اضافة الدولة " + model.Name_Arab + " بنجاح ";
                    className = "success";
                }
                status = true;
            }
            Thread.Sleep(2500);
            return Json(new { status = status, message = message, className = className });
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var model = _countryService.GetID(id);
            if (model != null)
            {
                try
                {
                    _countryService.Delete(model.BaseId);
                }
                catch (Exception e)
                {
                    return Json(new { success = false, message = "هذه الدولة مربوط عليها بيانات أخري" });
                }
            }

            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }


        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {

            var data = DataSourceLoader.Load(_countryService.GetAll().AsQueryable(), loadOptions);
            //    var data = _itemService.GetItemForPurchaseOrder().AsQueryable().ToList();
            return Json(data);
        }
    }

    //public static class AjaxCustomBindingExtensions
    //{
    //    public static IQueryable<Country> ApplyPaging(this IQueryable<Country> data, int page, int pageSize)
    //    {
    //        if (pageSize > 0 && page > 0)
    //        {
    //            data = data.Skip((page - 1) * pageSize);
    //        }

    //        data = data.Take(pageSize);

    //        return data;
    //    }

    //    private static IEnumerable<AggregateFunctionsGroup> BuildInnerGroup<T>(IEnumerable<Country>
    //        group, Expression<Func<Country, T>> groupSelector)
    //    {
    //        return group.GroupBy(groupSelector.Compile())
    //            .Select(i => new AggregateFunctionsGroup
    //            {
    //                Key = i.Key,
    //                Member = groupSelector.MemberWithoutInstance(),
    //                Items = i.ToList()
    //            });
    //    }

    //    private static Func<IEnumerable<Country>, IEnumerable<AggregateFunctionsGroup>>
    //        BuildGroup<T>(Expression<Func<Country, T>> groupSelector, Func<IEnumerable<Country>,
    //            IEnumerable<AggregateFunctionsGroup>> selectorBuilder)
    //    {
    //        var tempSelector = selectorBuilder;
    //        return g => g.GroupBy(groupSelector.Compile())
    //            .Select(c => new AggregateFunctionsGroup
    //            {
    //                Key = c.Key,
    //                HasSubgroups = true,
    //                Member = groupSelector.MemberWithoutInstance(),
    //                Items = tempSelector.Invoke(c).ToList()
    //            });
    //    }

    //    public static IEnumerable ApplyGrouping(this IQueryable<Country> data, IList<GroupDescriptor>
    //        groupDescriptors)
    //    {
    //        if (groupDescriptors != null && groupDescriptors.Any())
    //        {
    //            Func<IEnumerable<Country>, IEnumerable<AggregateFunctionsGroup>> selector = null;
    //            foreach (var group in groupDescriptors.Reverse())
    //            {
    //                if (selector == null)
    //                {
    //                    if (group.Member == "BaseId")
    //                    {
    //                        selector = Data => BuildInnerGroup(Data, o => o.BaseId);
    //                    }
    //                    else if (group.Member == "Name_Arab")
    //                    {
    //                        selector = Data => BuildInnerGroup(Data, o => o.Name_Arab);
    //                    }
    //                    else if (group.Member == "Name_Eng")
    //                    {
    //                        selector = Data => BuildInnerGroup(Data, o => o.Name_Eng);
    //                    }
    //                }
    //                else
    //                {
    //                    if (group.Member == "BaseId")
    //                    {
    //                        selector = BuildGroup(o => o.BaseId, selector);
    //                    }
    //                    else if (group.Member == "Name_Arab")
    //                    {
    //                        selector = BuildGroup(o => o.Name_Arab, selector);
    //                    }
    //                    else if (group.Member == "Name_Eng")
    //                    {
    //                        selector = BuildGroup(o => o.Name_Eng, selector);
    //                    }
    //                }
    //            }

    //            return selector.Invoke(data).ToList();
    //        }

    //        return data.ToList();
    //    }

    //    private static IQueryable<Country> AddSortExpression(IQueryable<Country> data, ListSortDirection
    //        sortDirection, string memberName)
    //    {
    //        if (sortDirection == ListSortDirection.Ascending)
    //        {
    //            switch (memberName)
    //            {
    //                case "BaseId":
    //                    data = data.OrderBy(order => order.BaseId);
    //                    break;
    //                case "Name_Arab":
    //                    data = data.OrderBy(order => order.Name_Arab);
    //                    break;
    //                case "Name_Eng":
    //                    data = data.OrderBy(order => order.Name_Eng);
    //                    break;
    //            }
    //        }
    //        else
    //        {
    //            switch (memberName)
    //            {
    //                case "BaseId":
    //                    data = data.OrderByDescending(order => order.BaseId);
    //                    break;
    //                case "Name_Eng":
    //                    data = data.OrderByDescending(order => order.Name_Eng);
    //                    break;
    //                case "Name_Arab":
    //                    data = data.OrderByDescending(order => order.Name_Arab);
    //                    break;
    //            }
    //        }

    //        return data;
    //    }

    //    public static IQueryable<Country> ApplySorting(this IQueryable<Country> data,
    //        IList<GroupDescriptor> groupDescriptors, IList<SortDescriptor> sortDescriptors)
    //    {
    //        if (groupDescriptors != null && groupDescriptors.Any())
    //        {
    //            foreach (var groupDescriptor in groupDescriptors.Reverse())
    //            {
    //                data = AddSortExpression(data, groupDescriptor.SortDirection, groupDescriptor.Member);
    //            }
    //        }

    //        if (sortDescriptors != null && sortDescriptors.Any())
    //        {
    //            foreach (SortDescriptor sortDescriptor in sortDescriptors)
    //            {
    //                data = AddSortExpression(data, sortDescriptor.SortDirection, sortDescriptor.Member);
    //            }
    //        }

    //        return data;
    //    }

    //    public static IQueryable<Country> ApplyFiltering(this IQueryable<Country> data,
    //        IList<IFilterDescriptor> filterDescriptors)
    //    {
    //        if (filterDescriptors.Any())
    //        {
    //            data = data.Where(ExpressionBuilder.Expression<Country>(filterDescriptors, false));
    //        }

    //        return data;
    //    }
    //}
}