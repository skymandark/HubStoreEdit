using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Service.HubStore.Castle.DynamicLinqQueryBuilder;
using CoreOne;
using CoreOne.HubStore.Dtos;
using Service.Extensions;

namespace HubStore.Controllers
{
    [Authorize]
    public class ItemsController : Controller
    {
        private readonly IItemService _itemService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IActiveIngredientService _activeIngredientService;
        private readonly ISectionService _sectionService;
        private readonly IVendorService _vendorService;
        private readonly IItemDiscountService _itemDiscountService;
        private readonly IMedicineFormService _medicineFormService;
        private readonly IPackageService _packageService;
        private readonly ITradeTypeService _tradeTypeService;
        private readonly IScientificGroupService _scientificGroupService;
        private readonly IMapper _mapper;
        private readonly IHowToUSeService _howToUSeService;
        private readonly IItemFlagDetailService _itemFlagDetailService;
        private readonly IItemFlagService _itemFlagService;
        private readonly IItemFlagValueService _itemFlagValueService;
        private readonly IItemFlagMasterService _itemFlagMasterService;
        private readonly IFlagTypeService _flagTypeService;
        private readonly IItemFlagDefService _itemFlagDefService;
        private readonly IItemFlagsService _itemFlagsService;
        private readonly IImportTypeService _importTypeService;
        private readonly IItemActiveIngredientsService _itemActiveIngredientsService;
        private readonly IDatabaseTransaction _databaseTransaction;
        private readonly IPackageTransactionTypeService _packageTransactionTypeService;
        private readonly IItemPackageService _itemPackageService;
        public ItemsController(IItemService itemService, IMainItemService mainItemService, ISubItemService subItemService, IActiveIngredientService activeIngredientService, ISectionService sectionService, IVendorService vendorService, IItemDiscountService itemDiscountService, IMedicineFormService medicineFormService, IPackageService packageService, ITradeTypeService tradeTypeService, IScientificGroupService scientificGroupService, IMapper mapper, IHowToUSeService howToUSeService, IItemFlagDetailService itemFlagDetailService, IItemFlagService itemFlagService, IItemFlagValueService itemFlagValueService, IItemFlagMasterService itemFlagMasterService, IFlagTypeService flagTypeService, IItemFlagDefService itemFlagDefService, IItemFlagsService itemFlagsService, IImportTypeService importService, IItemActiveIngredientsService itemActiveIngredientsService, IDatabaseTransaction databaseTransaction, IPackageTransactionTypeService packageTransactionTypeService, IItemPackageService itemPackageService)
        {
            _packageTransactionTypeService = packageTransactionTypeService;
            _databaseTransaction = databaseTransaction;
            _itemService = itemService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _activeIngredientService = activeIngredientService;
            _sectionService = sectionService;
            _vendorService = vendorService;
            _itemDiscountService = itemDiscountService;
            _medicineFormService = medicineFormService;
            _packageService = packageService;
            _tradeTypeService = tradeTypeService;
            _scientificGroupService = scientificGroupService;
            _mapper = mapper;
            _howToUSeService = howToUSeService;
            _itemFlagDetailService = itemFlagDetailService;
            _itemFlagService = itemFlagService;
            _itemFlagValueService = itemFlagValueService;
            _itemFlagMasterService = itemFlagMasterService;
            _flagTypeService = flagTypeService;
            _itemFlagDefService = itemFlagDefService;
            _itemFlagsService = itemFlagsService;
            _importTypeService = importService;
            _itemActiveIngredientsService = itemActiveIngredientsService;
            _itemPackageService = itemPackageService;
        }

        [AuthorizedAction]
        public IActionResult Index(int? id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userCanDo = new UserCanDoDto()
            {
                /* ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel) */ // User Can Export Excel
            };
            return View(userCanDo);
        }

        //public IActionResult Read(int pageSize, int skip)
        //{
        //    var data = _itemService.GetAllItems().ToList();

        //    return Json(data);
        //}

        public IActionResult GetAllItems()
        {
            var items = _itemService.GetAllItems().ToList();
            return Json(new { data = items });
        }

        public IActionResult GetItemsForIndex()
        {
            var items = _itemService.GetItemsForIndex().ToList();
            return Json(new { data = items });
        }


        public IActionResult Save(int id, bool IsCopy)
        {
            var model = new ItemVm()
            {

                SectionsList = _sectionService.GetAll().ToList(),
                MainItemList = _mainItemService.GetAll().ToList(),
                //ActiveIngredientList = _activeIngredientService.GetAll().ToList(),
                MedicineFormList = _medicineFormService.GetAll().ToList(),
                PackageList = _packageService.GetAll().ToList(),
                ScientificGroupList = _scientificGroupService.GetAll().ToList(),
                TradeTypeList = _tradeTypeService.GetAll().ToList(),
                VendorList = _vendorService.GetAll().ToList(),
                SubItemList = _subItemService.GetAll().ToList(),
                HowToUseList = _howToUSeService.GetAll().ToList(),
                ImportTypesList = _importTypeService.GetAll().Where(x => x.BaseId != 3).ToList(),
                Item = new Item(),
                ItemFlagDefs = new SelectList(_itemFlagDefService.GetAll().ToList(), "BaseId", "NameArab")
            };

            if (id == 0)
            {
                return View(model);
            }
            else
            {
                var item = _itemService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
                //  model.ImportTypesList = _importTypeService.GetAll().ToList();
                model.MainItemList = _mainItemService.GetAll().ToList();
                model.SectionsList = _sectionService.GetAll().ToList();
                model.Item = item;
                model.SectionsList = _sectionService.GetAll().ToList();
                model.MainItemList = _mainItemService.GetAll().ToList();
                //model.ActiveIngredientList = _activeIngredientService.GetAll().ToList();
                model.MedicineFormList = _medicineFormService.GetAll().ToList();
                model.PackageList = _packageService.GetAll().ToList();
                model.ScientificGroupList = _scientificGroupService.GetAll().ToList();
                model.TradeTypeList = _tradeTypeService.GetAll().ToList();
                model.VendorList = _vendorService.GetAll().ToList();
                model.SubItemList = _subItemService.GetAll().ToList();
                model.HowToUseList = _howToUSeService.GetAll().ToList();
                model.IsPromoted = item.IsPromoted;
                model.OfferStartDate = item.OfferStartDate;
                model.OfferEndDate = item.OfferEndDate;
                model.OfferEndedDate = item.OfferEndedDate;
                var selectedValues = _itemFlagsService.GetAll().AsQueryable().Where(x => x.ItemId == id).Select(s => s.FlagId).ToList();
                model.ItemFlagDefs = new SelectList(_itemFlagDefService.GetAll().ToList(), "BaseId", "NameArab", selectedValues);
                model.ItemFlag = selectedValues;
                model.ItemActiveingreds = _itemActiveIngredientsService.GetItemActiveIngredientsByItemId(id);

                if (IsCopy == false)
                {
                    model.Item = item;
                }
                else
                {
                    item.BaseId = 0;
                    item.NameArab = item.NameArab + " عرض ";
                    model.Item = item;

                }

                return View(model);
            }
        }


        [HttpPost]
        public IActionResult Save(ItemVm itemVm)
        {
            var model = new SuccessMessageDto();
            try
            {
                itemVm.Item.BuySubPackageId = itemVm.Item.BuyMainPackageId;
                itemVm.Item.SellMainPackageId = itemVm.Item.BuyMainPackageId;
                itemVm.Item.SellSubPackageId = itemVm.Item.BuyMainPackageId;
                itemVm.BuySubPackageId = itemVm.Item.BuyMainPackageId;
                
                var userName = HttpContext.Session.GetString("UserName");
                var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                model = _itemService.AddNewItem(itemVm, userName, ipAddress);
                _databaseTransaction.Commit();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                _databaseTransaction.Rollback();
            }
            return Json(new { success = model.Success, message = model.Message, itemId = model.BaseId });
        }

        [HttpPost]
        public IActionResult SaveItemActiveIngredients(ItemActiveIngredientVm modelList)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();


            if (modelList.ItemActiveIngredientList != null)
            {
                if (modelList.ItemActiveIngredientList.Any())
                {
                    _itemActiveIngredientsService.AddNewActiveIngredients(modelList, userName, ipAddress);
                }
            }
            return Ok();
        }

        public IActionResult AddFlag(int id)
        {

            var model = new AddItemFlagMaster();
            model.BaseId = id;

            model.SelectedValues = _itemFlagValueService.GetAll().Where(x => x.ItemId == id).Select(s => s.ItemFlagDetailId).ToList();
            model.AllValues = new SelectList(_itemFlagDetailService.GetAll().Where(s => s.FlagTypeId == null).OrderBy(x => x.FlagDetailName).ToList(), "BaseId", "FlagDetailName", model.ItemFlagDetailId);
            model.MasterFlags = new SelectList(_itemFlagMasterService.GetAll().Where(s => s.FlagNatureId == 2).OrderBy(x => x.FlagMasterName).ToList(), "BaseId", "FlagMasterName");

            return View(model);
        }

        [HttpPost]
        public IActionResult AddFlag(ItemFlagsVm itemFlagsVm)
        {
            var userName = User.Identity.Name;
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var model = _itemFlagService.AddMasterFlag(itemFlagsVm, userName, ipAddress);
            return Json(new { success = model.Success, message = model.Message });
        }

        [HttpPost]
        public IActionResult ItemFlagValues(ItemFlagsVm itemFlagsVm)
        {
            itemFlagsVm.FlagTypeList = _flagTypeService.GetAll().ToList();
            var flagMasterData = _itemFlagMasterService.GetAll().AsQueryable()
                .Where(x => x.BaseId == itemFlagsVm.ItemFlagMasterId).ToList();
            if (itemFlagsVm.ItemFlagMasterId != 0)
            {
                var ss = itemFlagsVm.ItemFlagDetailList = _itemFlagDetailService.GetAll().AsQueryable()
                    .Where(x => x.ItemFlagMasterId == itemFlagsVm.ItemFlagMasterId).ToList();
                //var myDetailList = ss.Select(x => new {BaseId = x.BaseId}).ToList();

                itemFlagsVm.Count = flagMasterData.Select(x => x.FlagCount).FirstOrDefault();


                //var dataFormDb = from detail in _itemFlagDetailService.GetAll().AsQueryable()
                //    join value in _itemFlagValueService.GetAll().AsQueryable() on detail.BaseId equals value.ItemFlagDetailId into valueJoin
                //    from value in valueJoin.DefaultIfEmpty()
                //    where detail.ItemFlagMasterId == itemFlagsVm.ItemFlagMasterId
                //    select new ItemFlagValue()
                //    {
                //        ItemFlagDetailId = detail.BaseId,
                //        FlagValue = value.FlagValue
                //    };


                var detailIds = _itemFlagDetailService.GetAll().AsQueryable()
                    .Where(x => x.ItemFlagMasterId == itemFlagsVm.ItemFlagMasterId).Select(x => new { BaseId = x.BaseId }).ToList();

                var filtered = _itemFlagValueService.GetAll().AsQueryable()
                    .Where(x => detailIds.Any(y => y.BaseId == x.ItemFlagDetailId));


                //var val = _itemFlagValueService.GetAll().AsQueryable().Where(x=>x.ItemId == itemFlagsVm.ItemId).TakeWhile(x=>x.ItemFlagDetailId.)


                //var valuesId = _itemFlagValueService.GetAll().AsQueryable().Select(x => x.ItemFlagDetailId).Where(s=>s.Equals(detailIds)).ToList();

                //var itemValuesId = _itemFlagValueService.GetAll().Where(x => x.ItemId == itemFlagsVm.ItemId)
                //    .Select(s => s.ItemFlagDetailId).ToList();

                var flagValues = _itemFlagValueService.GetAll().AsQueryable().ToList();

                if (!filtered.Any())
                {
                    var joinedDetailAndValue =
                        _itemFlagDetailService.GetAll().AsQueryable()
                            .Select(a => new ItemFlagValue() { ItemFlagDetailId = a.BaseId, FlagValue = "" }).ToList();
                    itemFlagsVm.ItemFlagValueList = joinedDetailAndValue;
                    return View(itemFlagsVm);


                }

                if (flagValues.Any(x => x.ItemId == itemFlagsVm.ItemId && x.FlagValue != null))
                {
                    var joinedDetailAndValue = _itemFlagValueService.GetAll().AsQueryable().Where(x => x.ItemId == itemFlagsVm.ItemId)
                        .Join(
                            _itemFlagDetailService.GetAll().AsQueryable()
                                .Where(x => x.ItemFlagMasterId == itemFlagsVm.ItemFlagMasterId)
                            , value => value.ItemFlagDetailId, detail => detail.BaseId, (value, detail) => new { value, detail })
                        .Select(a => new ItemFlagValue() { ItemFlagDetailId = a.detail.BaseId, FlagValue = a.value.FlagValue }).ToList();
                    itemFlagsVm.ItemFlagValueList = joinedDetailAndValue;

                }

                else
                {
                    var joinedDetailAndValue =
                            _itemFlagDetailService.GetAll().AsQueryable()
                          .Select(a => new ItemFlagValue() { ItemFlagDetailId = a.BaseId, FlagValue = "" }).ToList();
                    itemFlagsVm.ItemFlagValueList = joinedDetailAndValue;
                }

                //itemFlagsVm.ItemFlagValueList = dataFormDb.ToList();
            }
            return View(itemFlagsVm);
        }


        public JsonResult GetMainItem(int sectionId)
        {
            var mainItemList = new List<MainItem>();
            mainItemList = _mainItemService.GetAll().AsQueryable().ToList();
            return Json(mainItemList);
        }

        public JsonResult GetSubItem(int mainItemId)
        {
            var subItemList = new List<SubItem>();
            subItemList = _subItemService.GetAll().AsQueryable().ToList();
            return Json(subItemList);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _itemService.FindBy(x => x.BaseId == id).FirstOrDefault();
            if (item != null)
            {
                try
                {
                    _itemService.Delete(item.BaseId);
                    _databaseTransaction.Commit();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    _databaseTransaction.Rollback();
                    return Json(new { success = false, message = "هذا الصنف مربوط عليه بيانات أخري" });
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

        public IActionResult GetDataByMainItemId(int? id)
        {
            IQueryable<SubItem> subItems = null;
            if (id == null)
                subItems = _subItemService.GetAll().Select(a => new SubItem() { BaseId = a.BaseId, SubItemName = a.SubItemName }).AsQueryable();
            else
                subItems = _subItemService.GetAll().Select(a => new SubItem() { BaseId = a.BaseId, SubItemName = a.SubItemName }).AsQueryable();
            return Json(new { data = subItems.Select(a => new { Id = a.BaseId, Name = a.SubItemName }).OrderBy(a => a.Name).ToList() });
        }

        public IActionResult GetDataByActiveIngredientId(int? id)
        {
            IQueryable<ActiveIngredient> activeIngredients = null;
            if (id == null)
                activeIngredients = _activeIngredientService.GetAll().Select(a => new ActiveIngredient() { BaseId = a.BaseId, ActiveIngredientName = a.ActiveIngredientName }).AsQueryable();
            else
                activeIngredients = _activeIngredientService.GetAll().Where(a => a.BaseId == id).Select(a => new ActiveIngredient() { BaseId = a.BaseId, ActiveIngredientName = a.ActiveIngredientName }).AsQueryable();
            return Json(new { data = activeIngredients.Select(a => new { Id = a.BaseId, Name = a.ActiveIngredientName }).OrderBy(a => a.Name).ToList() });
        }


        public JsonResult GetItemName(string term)
        {
            var itemList = _itemService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return Json(itemList);
        }

        public JsonResult GetItemId(int term)
        {
            var itemList = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return Json(itemList);
        }


        [HttpPost]
        public JsonResult Read(QueryBuilderFilterRule f, int pageSize, List<SortCriteria> sort, int page, int skip, int take)
        {
            IQueryable<ItemVm> data;
            var total = _itemService.GetAll().AsQueryable().Count();
            if (sort.Count > 0)
            {
                data = SortItems(_itemService.GetAllItems(), sort);
                data = data.BuildQuery(f).Skip(skip).Take(take).AsQueryable();
                total = data.BuildQuery(f).Count();
            }
            else
            {
                data = _itemService.GetAllItems().BuildQuery(f).Skip(skip).Take(take).AsQueryable();
                total = _itemService.GetAllItems().BuildQuery(f).Count();
            }
            return Json(new { total = total, data = data.ToList() });
        }


        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            if (loadOptions.Filter != null)
            {
                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                    {
                        if (loadOptions.Filter[0].ToString() == "NameArab")
                        {
                            var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                            var dataFromDb = _itemService.GetAllItems().AsQueryable();
                            var items = dataFromDb.Where(item => EF.Functions.Like(item.NameArab, newTerm));
                            return Json(items);
                        }
                    }
                }
            }

            var data = DataSourceLoader.Load(_itemService.GetAllItems().AsQueryable(), loadOptions);
            return Json(data);
        }


        public IActionResult ReadActiveIngredient(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_activeIngredientService.GetAll().AsQueryable(), loadOptions);
            return Json(data);
        }
        public IActionResult ReadActiveIngredientDate(int id)
        {
            var data = _itemActiveIngredientsService.GetAll().AsQueryable().Where(x => x.ItemId == id)
                .ToList();
            return Json(data);
        }

        private IQueryable<ItemVm> SortItems(IQueryable<ItemVm> data, List<SortCriteria> sort)
        {
            var query = data.AsQueryable();
            var columnName = sort.Select(x => x.field).FirstOrDefault();
            var direction = sort.Select(x => x.dir).FirstOrDefault();
            var orderByString = (columnName + " " + direction);
            //  query = data.OrderBy(orderByString == string.Empty ? "BaseId asc" : orderByString);
            return query;
        }

        public JsonResult GetItemNameSearch(string term)
        {
            var newTerm = LinqHelper.ReplaceStarWithPercent(term);
            if (term.Contains("*") || term.Contains("_  "))
            {
                var ItemList = _itemService.GetAll().AsQueryable().Where(x => EF.Functions.Like(x.NameArab.ToLower(), newTerm.ToLower()) || EF.Functions.Like(x.NameEng.ToLower(), newTerm.ToLower())).Select(x => new
                {
                    value = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    label = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    NameArab = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    BaseId = x.BaseId,
                    ExternalBarCode = x.ExternalBarCode

                });
                return Json(ItemList.Take(20).ToList());
            }
            else
            {
                var ItemList = _itemService.GetAll().AsQueryable().Where(x => x.NameArab.ToLower().Contains(term.ToLower()) || x.NameEng.ToLower().Contains(term.ToLower())).Select(x => new
                {
                    value = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    label = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    NameArab = x.NameEng + " " + x.CustomerPrice.GetValueOrDefault(),
                    BaseId = x.BaseId,
                    ExternalBarCode = x.ExternalBarCode

                });
                return Json(ItemList.Take(20).ToList());
            }

        }

        public JsonResult GetItemNameFromId(int id)
        {
            var item = _itemService.FindBy(x => x.BaseId == id).Select(x => new
            {
                ItemName = x.NameArab + " " + x.CustomerPrice.GetValueOrDefault(),
            }).FirstOrDefault();
            return Json(item);
        }

        public IActionResult RelateItemBackage(int id)
        {

            var model = new ItemPackageVm
            {
                ItemId = id,
                ItemName = _itemService.GetID(id).NameArab,
                PackagesList = _packageService.GetAll().Where(n => n.BaseId != 0).ToList(),
                PackageTransactionTypesList = _packageTransactionTypeService.GetAll().ToList(),
                ItemPackageVmList = (from itemP in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == id)
                                     join package in _packageService.GetAll().AsQueryable() on itemP.PackageId equals package.BaseId
                                     join type in _packageTransactionTypeService.GetAll().AsQueryable() on itemP.PackageTransactionTypeId equals type.BaseId
                                     select new ItemPackageVm
                                     {
                                         BaseId = itemP.BaseId,
                                         PackageId = itemP.PackageId,
                                         PackageName = package.NameArab,
                                         PackageTransactionTypeId = itemP.PackageTransactionTypeId,
                                         PackageTransactionTypeName = type.NameArab,
                                         PackageCount = itemP.PackageCount,
                                         LevelId = itemP.LevelId,
                                         IsDefault = itemP.IsDefault
                                     }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult RelateItemBackage(ItemPackageVm itemPackageVm)
        {
            var model = new SuccessMessageDto();
            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                model = _itemPackageService.AddNewItemPackage(itemPackageVm, userName, ipAddress);
                _databaseTransaction.Commit();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                _databaseTransaction.Rollback();
            }
            return Json(new { success = model.Success, message = model.Message});
        }

        public JsonResult GetPackagesForItemBuy(int id)
        {
            var list = (from i in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == id &&( n.PackageTransactionTypeId == 1 || n.PackageTransactionTypeId == 3))
                        join package in _packageService.GetAll().AsQueryable() on i.PackageId equals package.BaseId
                        select new
                        {
                            BaseId = i.BaseId,
                            NameArab = package.NameArab,
                            IsDefault = i.IsDefault
                        }).ToList();
            return Json(list);
        }

        public JsonResult GetPackagesForItemSell(int id)
        {
            var list = (from i in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == id && (n.PackageTransactionTypeId == 2 || n.PackageTransactionTypeId == 3))
                        join package in _packageService.GetAll().AsQueryable() on i.PackageId equals package.BaseId
                        select new
                        {
                            BaseId = i.BaseId,
                            NameArab = package.NameArab,
                            IsDefault = i.IsDefault
                        }).ToList();
            return Json(list);
        }
        //[HttpPost]
        //public JsonResult Read(QueryBuilderFilterRule f)
        //{
        //    var data = _itemService.GetAllItems().ToList();
        //    return Json(data);
        //}


        //private IQueryable<ItemVm> SortItems2(IQueryable<ItemVm> data, List<SortCriteria> sort)
        //{
        //    try
        //    {
        //        foreach (var item in sort)
        //        {
        //            switch (item.field)
        //            {
        //                case "BaseId":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.BaseId) : data.OrderBy(p => p.BaseId);
        //                    break;

        //                case "NameArab":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.NameArab) : data.OrderBy(p => p.NameArab);
        //                    break;
        //                case "NameEng":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.NameEng) : data.OrderBy(p => p.NameEng);
        //                    break;
        //                case "SectionName":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.SectionName) : data.OrderBy(p => p.SectionName);
        //                    break;
        //                case "MainItemName":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.MainItemName) : data.OrderBy(p => p.MainItemName);
        //                    break;

        //                case "SubItemName":
        //                    data = item.dir.Equals("desc", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.SubItemName) : data.OrderBy(p => p.SubItemName);
        //                    break;

        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e);
        //        return data;
        //    }
        //    return data;
        //}


    }


}