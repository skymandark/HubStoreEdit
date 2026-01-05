using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Service.Extensions;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;
namespace HubStore.Controllers
{
    [Authorize]
    public class SellOrderRequestController : Controller
    {


        private readonly ISellOrderHeaderService _SellOrderHeaderService;
        private readonly ISellOrderDetailsService _SellOrderDetailsService;
        private readonly IRequestService _requestService;
        private readonly IClientService _ClientService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IItemService _itemService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IPackageService _packageService;
        private readonly IMapper _mapper;
        private readonly ISupplierItemPriceService _supplierItemPriceService;
        private readonly IClientItemService _clientItemService;
        private IDataTempService _dataTempService;
        private readonly IClientService _clientService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly ISellOrderBonusLevelsService _sellOrderBonusLevelsService;
        private readonly IClientItemQuotaService _clientItemQuotaService;
        private readonly IClientRequestedItemService _clientRequestedItemService;
        private readonly ILogService _logService;
        private readonly IItemPackageService _itemPackageService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;

        public SellOrderRequestController(IClientItemService clientItemService, ISellOrderHeaderService SellOrderHeaderService, ISellOrderDetailsService SellOrderDetailsService, IRequestService requestService, IClientService ClientService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IItemService itemService, IPackageService packageService, ISystemUtilityService systemUtilityService, IMapper mapper, ISupplierItemPriceService supplierItemPriceService, IDataTempService dataTempService, IClientService clientService, IClientInvoiceHeaderService clientInvoiceHeaderService, ISellOrderBonusLevelsService sellOrderBonusLevelsService, IClientItemQuotaService clientItemQuotaService, IClientRequestedItemService clientRequestedItemService, ILogService logService, IItemPackageService itemPackageService, IItemCurrentBalanceService itemCurrentBalanceService)
        {
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _itemPackageService = itemPackageService;
            _clientItemQuotaService = clientItemQuotaService;
            _sellOrderBonusLevelsService = sellOrderBonusLevelsService;
            _clientRequestedItemService = clientRequestedItemService;
            _logService = logService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientService = clientService;
            _dataTempService = dataTempService;
            _SellOrderHeaderService = SellOrderHeaderService;
            _SellOrderDetailsService = SellOrderDetailsService;
            _requestService = requestService;
            _ClientService = ClientService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _itemService = itemService;
            _systemUtilityService = systemUtilityService;
            _packageService = packageService;
            _mapper = mapper;
            _supplierItemPriceService = supplierItemPriceService;
            _clientItemService = clientItemService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_SellOrderHeaderService.GetSellOrderRequestList(UserId).OrderByDescending(x => x.RequestId), loadOptions);
            return Json(data);
        }

        public IActionResult ReadFilterDx(DataSourceLoadOptions loadOptions, int clientId, DateTime SoDocDate, int BranchId)
        {

            var filterCount = loadOptions.Filter;
            if (filterCount == null)
            {
                var data = new List<SellOrderDetailsDto>();
                var dd = DataSourceLoader.Load(data, loadOptions);
                return Json(dd);
            }

            else
            {
                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2] != null)
                    {
                        if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                        {
                            if (loadOptions.Filter[0].ToString() == "ItemName")
                            {
                                var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                                var dataFromDb = _clientItemService.GetClientItemForSellOrder(clientId, SoDocDate, BranchId).AsQueryable();
                                var items = dataFromDb.Where(item => EF.Functions.Like(item.ItemName, newTerm));
                                return Json(GetQuotaQuantiy(clientId, items, SoDocDate));
                            }
                        }
                    }
                }

                if (loadOptions.Filter.Count == 3)
                {
                    if (loadOptions.Filter[2] != null)
                    {
                        if (loadOptions.Filter[2].ToString().Contains('*') || loadOptions.Filter[2].ToString().Contains('_'))
                        {
                            if (loadOptions.Filter[0].ToString() == "ItemNameEng")
                            {
                                var newTerm = LinqHelper.ReplaceStarWithPercent(loadOptions.Filter[2].ToString());
                                var dataFromDb = _clientItemService.GetClientItemForSellOrder(clientId, SoDocDate, BranchId).AsQueryable();
                                var items = dataFromDb.Where(item => EF.Functions.Like(item.ItemNameEng, newTerm));
                                return Json(GetQuotaQuantiy(clientId, items, SoDocDate));
                            }
                        }
                    }
                }
            }


            var data2 = DataSourceLoader.Load(_clientItemService.GetClientItemForSellOrder(clientId, SoDocDate, BranchId).AsQueryable(), loadOptions);
            return Json(GetQuotaQuantiy(clientId, data2.data.OfType<ItemSellOrderVm>(), SoDocDate));

        }

        public IActionResult Save(int id, int fromTemp, int doDelete, int withoutCommits)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            SellOrderRequestVm model = new SellOrderRequestVm();
            model.RequestId = id;
            model.BranchList = _branchService.GetAll().ToList();
            model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();

            if (fromTemp == 6)
            {
                if (doDelete == 1)
                {
                    _dataTempService.ClearTempData(TransactionTypeData.SellOrder, UserId);
                    model.SellOrderHeaderRequestReault = new SellOrderHeaderRequestReault();
                    model.SellOrderHeaderRequestReault.DocDate = DateTime.Today;
                    model.SellOrderHeaderRequestReault.Notes = null;
                    model.SellOrderHeaderRequestReault.DocHeaderId = null;
                    model.SellOrderHeaderRequestReault.ActionType = "I";
                    model.SellOrderHeaderRequestReault.ActionDate = DateTime.Now;
                    model.SellOrderHeaderRequestReault.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    model.SellOrderHeaderRequestReault.Hide = false;
                    model.SellOrderHeaderRequestReault.EntryDate = DateTime.Now;
                    model.SellOrderHeaderRequestReault.VatPercent = Convert.ToDecimal(_systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.UtilityValue).FirstOrDefault());
                    model.BranchList = _branchService.GetAll().ToList();
                    model.SellOrderHeaderRequestReault.DeliveryDate = DateTime.Now;
                    return View(model);
                }

                else
                {
                    var formsTemp = _dataTempService.GetTemp(TransactionTypeData.SellOrder, UserId);

                    var reqHeader = formsTemp?.Header.Replace(",\"DueDate\":\"Invalid date\",", ",");

                    var header = JsonConvert.DeserializeObject<SellOrderHeaderRequestReault>(reqHeader);
                    header.ClientName = _ClientService.GetAll().AsQueryable()
                        .Where(x => x.BaseId == header.ClientId).Select(s => s.NameArab).FirstOrDefault();
                    model.SellOrderHeaderRequestReault = header;

                    var detailDb = new List<SellOrderDetailsDto>();

                    if (formsTemp != null)
                        foreach (var item in formsTemp.DetailList)
                        {
                            var dataModel =
                                JsonConvert.DeserializeObject<SellOrderDetailsDto>(item.TempContent);
                            dataModel.TempOrder = item.TempOrder;
                            detailDb.Add(dataModel);
                        }
                    model.TempOrder = _dataTempService.GetLastTempOrder(TransactionTypeData.SellOrder, UserId);

                    var itemIds = detailDb.Select(x => x.ItemId).ToList();
                    var packageIds = detailDb.Select(x => x.ItemPackageId).ToList();
                    var items = _itemService.GetAll().AsQueryable().Where(x => itemIds.Contains(x.BaseId)).ToList();
                    var packages = _packageService.GetAll().AsQueryable().Where(x => packageIds.Contains(x.BaseId)).ToList();


                    var details = from detail in detailDb
                                  join item in items on detail.ItemId equals item.BaseId
                                  join itemPackages in _itemPackageService.GetAll().AsQueryable() on detail.ItemPackageId equals itemPackages.BaseId
                                  join package in _packageService.GetAll().AsQueryable() on itemPackages.PackageId equals package.BaseId
                                  select new SellOrderDetailsDto()
                                  {
                                      ItemId = detail.ItemId,
                                      ItemPackageId = detail.ItemPackageId,
                                      ItemName = item.NameArab,
                                      ItemNameEng = item.NameEng,
                                      AddedDiscountPercent = detail.AddedDiscountPercent,
                                      InQuantity = detail.InQuantity,
                                      InQuantityBonus = detail.InQuantityBonus,
                                      VatValue = detail.VatValue,
                                      TotalValue = detail.TotalValue,
                                      TotalPrice = detail.TotalPrice,
                                      Serial = detail.Serial,
                                      RemarksArab = detail.RemarksArab,
                                      Quantity = detail.Quantity,
                                      BonusQuantity = detail.BonusQuantity,
                                      AddedDiscountValue = detail.AddedDiscountValue,
                                      MainDiscountPercent = detail.MainDiscountPercent,
                                      NetValue = detail.NetValue,
                                      MainDiscountValue = detail.MainDiscountValue,
                                      Notes = detail.Notes,
                                      PackageName = package.NameArab,
                                      Price = detail.Price,
                                      RemarksEng = detail.RemarksEng,
                                      TempOrder = detail.TempOrder
                                  };
                    model.SellOrderDetailsDto = details.ToList();
                    return View(model);

                }
            }

            else
            {
                if (id == 0)
                {
                    model.SellOrderHeaderRequestReault = new SellOrderHeaderRequestReault();
                    model.SellOrderHeaderRequestReault.Notes = null;
                    model.SellOrderHeaderRequestReault.DocDate = DateTime.Today;
                    model.SellOrderHeaderRequestReault.DeliveryDate = DateTime.Today;
                    model.SellOrderHeaderRequestReault.DueDate = DateTime.Today;
                    model.SellOrderHeaderRequestReault.DocHeaderId = null;
                    model.SellOrderHeaderRequestReault.ActionType = "I";
                    model.SellOrderHeaderRequestReault.OrdersStatusDefId = 1;
                    model.SellOrderHeaderRequestReault.ActionDate = DateTime.Now;
                    model.SellOrderHeaderRequestReault.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    model.SellOrderHeaderRequestReault.Hide = false;
                    model.SellOrderHeaderRequestReault.EntryDate = DateTime.Now;
                    model.SellOrderHeaderRequestReault.VatPercent = Convert.ToDecimal(_systemUtilityService.GetAll().AsQueryable().Where(x => x.BaseId == 1).Select(x => x.UtilityValue).FirstOrDefault());
                    model.BranchList = _branchService.GetAll().ToList();
                    model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
                    return View(model);
                }
                else
                {

                    //model.BranchList = _branchService.GetAll().AsQueryable().Where(x => x.BaseId != 0).ToList();
                    model.ShipmentTypeList = _shipmentTypeService.GetAll().ToList();
                    model.SellOrderHeaderRequestReault = _SellOrderHeaderService.GetRequestHeader(id);
                    //model.SellOrderHeaderRequestReault.Notes = null;
                    model.SellOrderHeaderRequestReault.OrdersStatusDefId = 1;
                    model.SellOrderHeaderRequestReault.DocHeaderId = null;
                    model.SellOrderHeaderRequestReault.ActionType = "U";
                    model.SellOrderHeaderRequestReault.ActionDate = DateTime.Now;
                    model.SellOrderHeaderRequestReault.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
                    model.SellOrderHeaderRequestReault.Hide = false;
                    model.SellOrderDetailsDto = _SellOrderDetailsService.GetRequestDetails(id);
                    return View(model);
                }
            }
        }

        [HttpPost]
        public IActionResult Save(SellOrderRequestVm model)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var result = new RequestResultVm();
            model.SellOrderHeaderType.DocDate = DateTime.ParseExact(model.SellOrderHeaderType.DocDate.ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

            model.SellOrderHeaderType.DeliveryDate = DateTime.ParseExact(model.SellOrderHeaderType.DeliveryDate.ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

            model.SellOrderHeaderType.EntryDate = DateTime.Now;
            model.SellOrderHeaderType.OrdersStatusDefId = 1;

            if (model.RequestId == 0)
            {
                result = _requestService.Request_AddRequestSellOrder(6, model.RequestId, UserName, UserId, IPAddress, model.SellOrderHeaderType.ObjectToDataTable(), model.SellOrderDetailsType.ListToDataTable());
                result.STATUS = true;
                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.SellOrderHeadersRequest, null, SerializeObject(model.SellOrderHeaderType), requestId);
                _logService.AddLog(LogData.SellOrderDetailsRequest, null, SerializeObject(model.SellOrderDetailsType), requestId);
            }
            else
            {
                result = _requestService.Request_AddRequestSellOrder(6, model.RequestId, UserName, UserId, IPAddress, model.SellOrderHeaderType.ObjectToDataTable(), model.SellOrderDetailsType.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.SellOrderHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.SellOrderDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.SellOrderHeadersRequest, oldHeader, SerializeObject(model.SellOrderHeaderType), model.RequestId);
                _logService.AddLog(LogData.SellOrderDetailsRequest, oldDetail, SerializeObject(model.SellOrderDetailsType), model.RequestId);
            }
            return Json(new { success = result.STATUS, message = result.MESSAGE });
        }

        public JsonResult GetClientDelegate(int ClientId)
        {
            var supplierDelegate = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == ClientId).Select(x => x.SalesPerson).FirstOrDefault();
            return Json(supplierDelegate);
        }

        [HttpGet]
        public IActionResult LostItems()
        {
            return View();

        }
        public IActionResult LostItemsdx(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_clientRequestedItemService.GetLostItems(), loadOptions);
            return Json(data);
        }

        [HttpPost]
        public IActionResult EditItemRequestState(List<DeliveredItemVm> deliveredItemVm)
        {
            var successModel = _clientRequestedItemService.UpdateDeliverState(deliveredItemVm);
            return Json(new { success = successModel.Success, message = successModel.Message });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _requestService.Request_DeleteRequest(id);
            }
            catch (Exception e)
            {

                Console.WriteLine(e);

                return Json(new { success = false, message = "طلب امر البيع مربوط عليه بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }
        public JsonResult GetClientName(string term)
        {
            var customerList = _ClientService.GetAll().AsQueryable().Where(x => x.NameArab.Contains(term)).Select(x => new
            {
                value = x.NameArab,
                label = x.NameArab,
                ClientName = x.NameArab,
                ClientId = x.BaseId,
                Address = x.AddressArab,
                Phone = x.Phone,
                DoctorName = x.DoctorName

            }).Take(20).ToList();
            return Json(customerList);
        }

        public JsonResult GetClientId(int term)
        {
            var ClientList = _ClientService.GetAll().AsQueryable().Where(x => x.BaseId == term).Select(x => new
            {
                value = x.BaseId,
                label = x.BaseId,
                ClientName = x.NameArab,
                ClientId = x.BaseId,

                Address = x.AddressArab,
                Phone = x.Phone,
                DoctorName = x.DoctorName
            }).Take(20).ToList();
            return Json(ClientList);
        }


        public ActionResult GetPriceFromSuppliers(int supplierId, int itemId)
        {

            var prices = _supplierItemPriceService.GetAll().AsQueryable().Where(x => x.ItemId == itemId && x.SupplierId == supplierId
                         && x.EndDate == null).Select(a => new { Price = a.Price }).FirstOrDefault();

            return Json(prices);
        }

        public ActionResult GetPriceFromItems(int itemId)
        {
            var prices = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == itemId).Select(a => new { Price = a.UnitPrice }).FirstOrDefault();
            return Json(prices);
        }
        public ActionResult GetSubPackageForItem(int itemId)
        {
            var packageId = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == itemId).Select(a => new { PackageId = a.BuySubPackageId }).FirstOrDefault();
            return Json(packageId);
        }

        public ActionResult GetItemName(int itemId)
        {
            var itemName = _itemService.GetAll().AsQueryable().Where(x => x.BaseId == itemId).Select(a => new { ItemName = a.NameArab }).FirstOrDefault();
            return Json(itemName);
        }

        //Get SellOrderDetails and Discounts
        public IActionResult SellOrderPrevDiscounts(DataSourceLoadOptions loadOptions, int ItemId, int ClientId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var Data = _SellOrderDetailsService.SellOrderPrevDiscounts(ItemId, ClientId);
            var SerialCounter = 1;
            foreach (var item in Data)
            {

                item.Serial = SerialCounter++;
            }

            var data = DataSourceLoader.Load(Data, loadOptions);
            return Json(data);
        }

        public bool GetUserFlag(int PinCode, int serial, int flag)
        {

            var Result = Helpers.Helpers.CheckUserFlag(PinCode, serial, flag);
            return Result;
        }

        [HttpPost]
        public IActionResult SendTemp(DataTempSend data)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            _dataTempService.PostTemp(TransactionTypeData.SellOrder, userId, data.Header, data.Detail, data.TempOrder, data.IsUpdate, userName, iPAddress);
            return Ok();
        }

        [HttpPost]
        public IActionResult RemoveTemp(int tempOrder)
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.DeleteTemp(TransactionTypeData.SellOrder, userId, tempOrder);
            return Ok();
        }

        [HttpPost]
        public IActionResult ClearTempData()
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.ClearTempData(TransactionTypeData.SellOrder, userId);
            return Ok();
        }

        public IActionResult CheckIfTempExist()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var count = _dataTempService.GetTempCount(TransactionTypeData.SellOrder, userId);
            var result = count > 0;
            return Json(new { exist = result });
        }

        [HttpPost]
        public IActionResult SendClientRequestedItem(int clientId, int itemId, int askQuantity, int balanceQuantity)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            var result =
                _clientRequestedItemService.AddNewClientRequestedItem(clientId, itemId, askQuantity, balanceQuantity,
                    userName, iPAddress);
            return Json(new { success = result.Success, message = result.Message });
        }

        public IActionResult GetClientTargetAndWithdraws(int ClientId)
        {
            var clientTarget = _clientService.GetAll().AsQueryable().Where(x => x.BaseId == ClientId)
                .Select(x => x.ClientTarget).FirstOrDefault();

            var CurrentMonthDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var PrevMonthDate = CurrentMonthDate.AddMonths(-1);

            var PrevWithdraws = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= CurrentMonthDate.AddMonths(-1) && x.DocDate <= CurrentMonthDate.AddDays(-1) && x.ClientId == ClientId).Select(x => x.NetValue).Sum();

            var CurrentMonthWithdraws = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= CurrentMonthDate && x.DocDate <= CurrentMonthDate.AddMonths(1).AddDays(-1) && x.ClientId == ClientId).Select(x => x.NetValue).Sum();

            var data = new ClientTargetVm()
            {
                ClientTarget = clientTarget,
                LastMonthWithdraws = PrevWithdraws,
                CurrentMonthWithdraws = CurrentMonthWithdraws
            };
            return Json(data);
        }


        public JsonResult GetBonusQty(int Quantity, int ItemId, DateTime DocDate)
        {
            decimal BonusQty = 0;
            if (DocDate != DateTime.ParseExact("0001/01/01", "yyyy/MM/dd", CultureInfo.InvariantCulture))
            {
                BonusQty = _sellOrderBonusLevelsService.GetBonusQty(Quantity, ItemId, DocDate);
            }
            return Json(new { bonusQuantity = BonusQty });
        }

        public List<ItemSellOrderVm> GetQuotaQuantiy(int ClientId, IEnumerable<ItemSellOrderVm> loadResult, DateTime DocDate)
        {
            var sdfds = loadResult.ToList();
            var UpdatedList = _clientItemQuotaService.GetQuotaQuantity(ClientId, loadResult.ToList(), DocDate);
            return UpdatedList;
        }

        public JsonResult CheckBranchClassificationId(int CurrentBranchId, int OldBranchId)
        {

            bool current = false; bool Prev = false;
            var currentBranchClassId = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == CurrentBranchId).Select(x => x.BranchClassificationId).FirstOrDefault();
            var oldBranchClassId = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == OldBranchId).Select(x => x.BranchClassificationId).FirstOrDefault();

            if (currentBranchClassId == 2)
            {
                current = true;
            }
            if (oldBranchClassId != null)
            {
                if (oldBranchClassId == 2)
                    Prev = true;
            }

            return Json(new { Current = current, Prev = Prev });


        }

        public JsonResult GetItemDetails(int clientId, DateTime SoDocDate, int BranchId, int itemId)
        {
            var data2 = _clientItemService.GetClientItemForSellOrderAutoComplete(clientId, SoDocDate, BranchId, itemId).ToList();
            return Json(GetQuotaQuantiy(clientId, data2.OfType<ItemSellOrderVm>(), SoDocDate));
        }

        //public JsonResult GetItemBalance(int itemId, int itemPackageId, int branchId)
        //{
        //    var result = _clientItemService.GetBalanceForItem(itemId, itemPackageId, branchId);
        //    return Json(result);
        //}

        //public JsonResult GetItemPackageWithBalance(int itemId, int branchId)
        //{
        //    List<PriceVm> prices = new List<PriceVm>();
        //    List<ItemPackageBalanceVM> result = new List<ItemPackageBalanceVM>();

        //    var itemBalanceList = _itemCurrentBalanceService.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.BranchId == branchId);
        //    var itemPackageList = _itemPackageService.GetAll().AsQueryable().Include(n => n.Package).Where(n => n.ItemId == itemId);

        //    foreach (var item in itemBalanceList)
        //    {
        //        var quantityOfLevel = _itemPackageService.QuantityOfItemPackageInLevel1(item.ItemPackageId, item.ItemId);
        //        var price = item.ConsumerPrice * quantityOfLevel;

        //        prices.Add(new PriceVm
        //        {
        //            Price = price,
        //            PriceInBalance = item.ConsumerPrice
        //        });

        //    }

        //    foreach (var price in prices)
        //    {
        //        foreach (var item in itemPackageList)
        //        {
        //            var quantityOfLevel = _itemPackageService.CountOfLevel1OnItemPackage(item.BaseId, item.ItemId);

        //            var r = new ItemPackageBalanceVM()
        //            {
        //                Balance = _itemCurrentBalanceService.GetBalanceForItem(item.ItemId, item.BaseId, branchId, price.PriceInBalance),
        //                ItemPackageId = item.BaseId,
        //                ItemPackageName = item.Package.NameArab,
        //                Price = price.Price / quantityOfLevel
        //            };

        //            result.Add(r);
        //        }
        //    }

        //    return Json(result);
        //}

        public JsonResult GetItemPackageWithBalance(int itemId, int branchId)
        {
            var PriceList = _itemCurrentBalanceService.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.BranchId == branchId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService , n.ItemPackageId , n.ItemId , n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                ConsumerPrice = n.ConsumerPrice,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                BranchId = n.BranchId,
                BalanceQuantity = n.BalanceQuantity,
            }).GroupBy(n => n.PriceOfLevel1).Select(n => n.Key).ToList();

            var itemPackageList = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == itemId).ToList();

            var result = (from price in PriceList
                         from itemPackage in itemPackageList
                         from pack in _packageService.GetAll().ToList().Where(n => n.BaseId == itemPackage.PackageId)
                         select new ItemPackageBalanceVM()
                         {
                             Balance = _itemCurrentBalanceService.GetBalanceForItem(itemPackage.ItemId, itemPackage.BaseId, branchId, price),
                             ItemPackageId = itemPackage.BaseId,
                             ItemPackageName = pack.NameArab,
                             Price = price / _itemPackageService.QuantityOfItemPackageInLevel1(itemPackage.BaseId, itemPackage.ItemId)
                         }).ToList();

            return Json(result);
        }

    }
}