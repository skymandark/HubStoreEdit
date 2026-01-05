
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore;
using HubStore.Helpers;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Service.Extensions;
using Service.HubStore.Helpers;
using static Newtonsoft.Json.JsonConvert;

namespace MedicalStore.Controllers
{

    [Authorize]
    public class TransferOrderRequestController : Controller
    {

        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IBranchService _branchService;
        private readonly IShipmentTypeService _shipmentTypeService;
        private readonly IDataTempService _dataTempService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IItemService _itemService;
        private readonly ITransferOrderDetailService _transferOrderDetailService;
        private readonly IRequestService _requestService;
        private readonly ILogService _logService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IItemBalanceService _itemBalanceService;
        

        public TransferOrderRequestController( IItemBalanceService itemBalanceService, ITransferOrderHeaderService transferOrderHeaderService, IBranchService branchService, IShipmentTypeService shipmentTypeService, IDataTempService dataTempService, ISystemUtilityService systemUtilityService, IItemService itemService, ITransferOrderDetailService transferOrderDetailService, IRequestService requestService, ILogService logService, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _requestService = requestService;
            _logService = logService;
            _transferOrderDetailService = transferOrderDetailService;
            _itemService = itemService;
            _systemUtilityService = systemUtilityService;
            _dataTempService = dataTempService;
            _branchService = branchService;
            _shipmentTypeService = shipmentTypeService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _itemBalanceService = itemBalanceService;
            
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetQuantityEditForm(int id)
        {
            var details = _transferOrderDetailService.GetRequestDetails(id);
            var model = new QuantitiesEditVm
            {
                RequestId = id,
                Details = details,
                Quantities = details.Select(d => new QuantitiesEditItem
                {
                    ItemId = d.ItemId,
                    NewQuantity = d.Quantity
                }).ToList()
            };
            return PartialView("QuantityEdit", model);
        }

        [HttpPost]
        public IActionResult SaveQuantities(QuantitiesEditVm model)
        {
            try
            {
                // Validate request
                var header = _transferOrderHeaderService.GetRequestHeader(model.RequestId);
                if (header == null)
                    return Json(new { success = false, message = "لا يمكن تعديل هذا الطلب" });

                // Get existing details
                var existingDetails = _transferOrderDetailService.GetRequestDetails(model.RequestId);

                // Validate input quantities
                foreach (var quantity in model.Quantities)
                {
                    var existingDetail = existingDetails.FirstOrDefault(d => d.ItemId == quantity.ItemId);
                    if (existingDetail == null)
                        return Json(new { success = false, message = "صنف غير موجود في الطلب" });

                    if (quantity.NewQuantity <= 0)
                        return Json(new { success = false, message = "الكمية يجب أن تكون أكبر من صفر" });

                    // Optional: Add additional validation if needed
                    // For example, check if new quantity is not greater than a maximum allowed quantity
                }

                // Prepare details for update
                var updatedDetails = existingDetails.Select(d =>
                {
                    var newQuantity = model.Quantities.First(q => q.ItemId == d.ItemId).NewQuantity;
                    return new TransferOrderDetailsDto
                    {
                        ItemId = d.ItemId,
                        Quantity = newQuantity,
                        Price = d.Price,
                        InQuantity = d.InQuantity,
                    };
                }).ToList();

                var updateResult = _transferOrderDetailService.UpdateRequestDetailsQuantities(model.RequestId, updatedDetails);

                if (updateResult)
                {
                    return Json(new { success = true, message = "تم تحديث الكميات بنجاح" });
                }
                else
                {
                    return Json(new { success = false, message = "فشل تحديث الكميات" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                _logService.AddLog(LogData.TransferOrderDetailsRequest, null, ex.ToString(), model.RequestId);
                return Json(new { success = false, message = "حدث خطأ أثناء الحفظ" });
            }
        }


        // بتجيب كل طلبات الشراء المعلقة
        public IActionResult ReadDx(DataSourceLoadOptions loadOptions)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var data = DataSourceLoader.Load(_transferOrderHeaderService.GetTransferOrderRequestList(UserId).OrderByDescending(x => x.RequestId), loadOptions);
            return Json(data);
        }

        // بتجيب الاصناف و رصيدها فى المخزن و الكمية فى الطريق
        public IActionResult ReadFilterDx(DataSourceLoadOptions loadOptions, DateTime SoDocDate, int BranchId)
        {
            var filterCount = loadOptions.Filter;
            var UserId = HttpContext.Session.GetString("UserId");

            var data2 = DataSourceLoader.Load(_transferOrderDetailService.GetItemsForTransferOrder(SoDocDate, BranchId, UserId), loadOptions);
            var castData = data2.data.Cast<ItemTransferOrderVm>();
            var finalData = GetPendingTransfers(BranchId, UserId, castData.ToList());
            return Json(finalData);

        }

        public List<ItemTransferOrderVm> GetPendingTransfers(int BranchId, string userId, List<ItemTransferOrderVm> list)
        {
            // جلب الطلبات المطلوبة مرة واحدة
            var req = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 29 && x.Status == 55 && x.UserId == userId &&
               (x.RequestDefId == 23 || x.RequestDefId == 24))
                .ToList();

            var transferHeaders = new List<RequestTransferOrderHeaderDto>();
            var transferDetails = new List<TransferOrderDetailsDto>();

            foreach (var item in req)
            {
                if (item.RequestDefId == 23)
                {
                    var transferHeader = JsonConvert.DeserializeObject<RequestTransferOrderHeaderDto>(item.RequestContent);
                    transferHeader.BaseId = item.RequestId;
                    transferHeaders.Add(transferHeader);
                }
                else if (item.RequestDefId == 24)
                {
                    var transferDetail = JsonConvert.DeserializeObject<TransferOrderDetailsDto>(item.RequestContent);
                    transferDetail.TransferOrderId = item.RequestId;
                    transferDetails.Add(transferDetail);
                }
            }

            // تجميع الكميات المعلقة لكل صنف بطريقة أسرع
            var relevantHeaders = transferHeaders.Where(x => x.FromBranchId == BranchId).ToDictionary(h => h.BaseId);
            var pendingTransferOrders = transferDetails
                .Where(d => relevantHeaders.ContainsKey(d.TransferOrderId))
                .GroupBy(d => d.ItemId)
                .ToDictionary(g => g.Key, g => g.Sum(d => d.Quantity));

            // جلب كل أرصدة الأصناف مرة واحدة باستخدام Batch Processing
            var itemIds = list.Select(x => x.ItemId).Distinct().ToList();
            var balances = GetItemBalanceValue(itemIds, new[] { BranchId });

            // استخدام LINQ لتسريع العملية وتجنب الحلقات المتداخلة
            var finalData = list
                .Select(item =>
                {
                    try
                    {
                        var currentBalance = balances.GetValueOrDefault((item.ItemId, BranchId), 0);
                        var pendingQty = pendingTransferOrders.GetValueOrDefault(item.ItemId, 0);
                        var availableBalance = currentBalance - pendingQty;
                        return availableBalance > 0 ? new ItemTransferOrderVm
                        {
                            ItemId = item.ItemId,
                            ItemName = item.ItemNameEng,
                            ItemNameEng = item.ItemNameEng,
                            SectionName = item.SectionName,
                            MainItemName = item.MainItemName,
                            SubItemName = item.SubItemName,
                            ItemCostPrice = item.ItemCostPrice,
                            VendorName = item.VendorName,
                            BuyMainPackageId = item.BuyMainPackageId,
                            BuyMainPackageName = item.BuyMainPackageName,
                            BuySubPackageName = item.BuySubPackageName,
                            BuyTradeTypeName = item.BuyTradeTypeName,
                            MedicineFormName = item.MedicineFormName,
                            ScientificGroupName = item.ScientificGroupName,
                            SellMainPackageName = item.SellMainPackageName,
                            SellSubPackageName = item.SellSubPackageName,
                            SellTradeTypeName = item.SellTradeTypeName,
                            Quantity = 0,
                            BonusQuantity = 0,
                            StockAccount = item.ItemId == 80 ? (int?)item.ItemCostPrice : (int?)availableBalance,
                            IsDeficient = item.IsDeficient,
                            QuotaQuantity = item.QuotaQuantity,
                            IsAdmin = false,
                            NoVat = item.NoVat,
                            IsPromoted = item.IsPromoted,
                            OfferStartDate = item.OfferStartDate,
                            OfferEndDate = item.OfferEndDate,
                            OfferEndedDate = item.OfferEndedDate,
                            ConsumerPrice = item.ConsumerPrice
                        } : null;
                    }
                    catch (Exception ex)
                    {
                        _logService.AddLog(LogData.TransferOrderDetailsRequest, null,
                            $"Error getting balance for Item {item.ItemId}: {ex.Message}", 0);
                        return null;
                    }
                })
                .Where(vm => vm != null)
                .GroupBy(vm => vm.ItemId).Select(g => g.First())
                .ToList();

            return finalData;
        }


        // بتعرض البيانات للمستخدم
        public IActionResult Save(int id, int fromTemp, int doDelete, bool IsApprovalRequest)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            TransferOrderRequestDto model = new TransferOrderRequestDto();
            model.RequestId = id;
            model.ToBranches = _branchService.GetAll().ToList();
            model.FromBranches = _branchService.GetAll().ToList();
            model.ShipmentTypes = _shipmentTypeService.GetAll().ToList();
            model.EntryDate = DateTime.Now;

            if (fromTemp == 1 && IsApprovalRequest == false)
            {
                if (doDelete == 1)
                    model = ClearTransferTemp(model, UserId, UserName, IPAddress);

                else
                    model = GetTransferTemp(model, UserId);
            }
            else if (IsApprovalRequest == false)
            {
                if (id == 0)
                    model = GetNewTransferRequestData(model, UserName, IPAddress);

                else
                    model = GetEditTransferRequest(model, id, UserName, IPAddress);
            }
            else if (IsApprovalRequest == true && id > 0)
            {
                model.RequestTransferOrderHeaderDto = _transferOrderHeaderService.GetRequestHeader(id);
                model.IsApprovalRequest = true;
                model.TransferOrderDetails = _transferOrderDetailService.GetRequestDetails(id);


            }
            return View(model);
        }

        // بتجيب البيانات اللازمة عند تعديل امر التحويل
        public TransferOrderRequestDto GetEditTransferRequest(TransferOrderRequestDto model, int id, string UserName, string IPAddress)
        {
            model.ShipmentTypes = _shipmentTypeService.GetAll().ToList();
            model.RequestTransferOrderHeaderDto = _transferOrderHeaderService.GetRequestHeader(id);
            model.ToBranches = _branchService.GetAll().AsQueryable().Where(x => x.BaseId > 0).ToList();
            model.FromBranches = _branchService.GetAll().AsQueryable().Where(x => x.BaseId > 0).ToList();
            model.RequestTransferOrderHeaderDto.DocHeaderId = null;
            model.RequestTransferOrderHeaderDto.ActionType = "U";
            model.RequestTransferOrderHeaderDto.ActionDate = DateTime.Now;
            model.RequestTransferOrderHeaderDto.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
            model.RequestTransferOrderHeaderDto.Hide = false;
            model.TransferOrderDetails = _transferOrderDetailService.GetRequestDetails(id);
            return model;
        }

        // تنظيف التمب من بيانات ال طلبات الشراء
        public TransferOrderRequestDto ClearTransferTemp(TransferOrderRequestDto model, string UserId, string UserName, string IPAddress)
        {

            _dataTempService.ClearTempData(TransactionTypeData.Transfer, UserId);
            model.RequestTransferOrderHeaderDto = new RequestTransferOrderHeaderDto();
            model.RequestTransferOrderHeaderDto.DocDate = DateTime.Today;
            model.RequestTransferOrderHeaderDto.Notes = null;
            model.RequestTransferOrderHeaderDto.DocHeaderId = null;
            model.RequestTransferOrderHeaderDto.ActionType = "I";
            model.RequestTransferOrderHeaderDto.ActionDate = DateTime.Now;
            model.RequestTransferOrderHeaderDto.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
            model.RequestTransferOrderHeaderDto.Hide = false;
            model.RequestTransferOrderHeaderDto.EntryDate = DateTime.Now;
            return model;
        }

        // البيانات اللازمة عند إضافة طلب شراء جديد
        public TransferOrderRequestDto GetNewTransferRequestData(TransferOrderRequestDto model, string UserName, string IPAddress)
        {

            model.RequestTransferOrderHeaderDto = new RequestTransferOrderHeaderDto();
            model.RequestTransferOrderHeaderDto.Notes = null;
            model.RequestTransferOrderHeaderDto.DocDate = DateTime.Today;
            model.RequestTransferOrderHeaderDto.DocHeaderId = null;
            model.RequestTransferOrderHeaderDto.ActionType = "I";
            model.RequestTransferOrderHeaderDto.ActionDate = DateTime.Now;
            model.RequestTransferOrderHeaderDto.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");
            model.RequestTransferOrderHeaderDto.Hide = false;
            model.RequestTransferOrderHeaderDto.EntryDate = DateTime.Now;
            return model;
        }

        // بنجيب بيانات امر التحويل من التمب
        public TransferOrderRequestDto GetTransferTemp(TransferOrderRequestDto model, string UserId)
        {
            var formsTemp = _dataTempService.GetTemp(TransactionTypeData.Transfer, UserId);

            //var header = JsonConvert.DeserializeObject<RequestTransferOrderHeaderDto>(formsTemp?.Header);
            var header = JsonConvert.DeserializeObject<RequestTransferOrderHeaderDto>(formsTemp?.Header);


            model.RequestTransferOrderHeaderDto = header;
            var detailDb = new List<TransferOrderDetailsDto>();
            if (formsTemp != null)
                foreach (var item in formsTemp.DetailList)
                {
                    var dataModel =
                        JsonConvert.DeserializeObject<TransferOrderDetailsDto>(item.TempContent);
                    dataModel.TempOrder = item.TempOrder;
                    detailDb.Add(dataModel);
                }
            model.TempOrder = _dataTempService.GetLastTempOrder(TransactionTypeData.Transfer, UserId);

            var itemIds = detailDb.Select(x => x.ItemId).ToList();
            var items = _itemService.GetAll().AsQueryable().Where(x => itemIds.Contains(x.BaseId)).ToList();
            var details = from detail in detailDb
                          join item in items on detail.ItemId equals item.BaseId
                          select new TransferOrderDetailsDto()
                          {
                              ItemId = detail.ItemId,
                              ItemName = item.NameArab,
                              ItemNameEng = item.NameEng,
                              InQuantity = detail.InQuantity,
                              Serial = detail.Serial,
                              RemarksArab = detail.RemarksArab,
                              Quantity = detail.Quantity,
                              Price = detail.Price,
                              RemarksEng = detail.RemarksEng,
                              TempOrder = detail.TempOrder
                          };
            model.TransferOrderDetails = details.ToList();
            return model;
        }

        // إضافة او تعديل طلب شراء
        [HttpPost]
        public IActionResult Save(TransferOrderRequestDto model)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var UserName = HttpContext.Session.GetString("UserName");
            var IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            var ToBranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == model.TransferOrderHeaderTypeVm.ToBranchId).Select(x => x.Name_Arab).FirstOrDefault();
            var FromBranchName = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == model.TransferOrderHeaderTypeVm.FromBranchId).Select(x => x.Name_Arab).FirstOrDefault();

            var result = new RequestResultVm();
            model.TransferOrderHeaderTypeVm.DocDate = DateTime.ParseExact(model.TransferOrderHeaderTypeVm.DocDate.ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            model.TransferOrderHeaderTypeVm.EntryDate = DateTime.Now;
            model.TransferOrderHeaderTypeVm.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");

            //var notificationDet = new NotificationDetailDto();
            //var notifyModel = new List<NotificationDetailDto>();
            //var notifiedUsers = Helpers.GetNotifiedUsersIds(_httpContextAccessor, RequestData.TransferOrderPendingStep, AuthApps.MedicalStoreId, RedirectPagesIds.TransferOrderRequest, null);
            //var notificationsList = new List<NotificationDetailDto>();

            if (model.RequestId == 0)
            {
                result = _requestService.Request_AddRequestTransferOrder(12, model.RequestId, UserName, UserId, IPAddress, model.TransferOrderHeaderTypeVm.ObjectToDataTable(), model.TransferOrderDetailsTypes.ListToDataTable());
                result.STATUS = true;
                var requestId = _requestService.GetAll().AsQueryable().OrderByDescending(x => x.RequestId).Select(x => x.RequestId).Max() + 1;
                _logService.AddLog(LogData.TransferOrderHeadersRequest, null, SerializeObject(model.TransferOrderHeaderTypeVm), requestId);
                _logService.AddLog(LogData.TransferOrderDetailsRequest, null, SerializeObject(model.TransferOrderDetailsTypes), requestId);



                //#region Add New TransferOrderRequest Notification 

                //foreach (var user in notifiedUsers)
                //{
                //    notificationDet = new NotificationDetailDto
                //    {
                //        Body = "تم إضافة طلب شراء جديد من فرع " + FromBranchName + " إلى فرع " + ToBranchName + " برقم " + result.RequestId + " بواسطة  " + UserName,
                //        ToBranchId = model.TransferOrderHeaderTypeVm.ToBranchId,
                //        FromBranchId = model.TransferOrderHeaderTypeVm.FromBranchId,
                //        NotificationDefId = NotifactionDefs.AddNewTransferOrderRequest,
                //        Subject = NotificationSubjects.AddNewTransferOrderRequest,
                //        RedirectUrl = NotificationRedirectPage.Approvals,
                //        NotificationStatusId = 1,
                //        UserId = user,
                //        IsAdd = true
                //    };
                //    notificationsList.Add(notificationDet);
                //}
                //notifyModel = _notificationDetailService.InsertNewNotification(notificationsList, UserName, IPAddress, result.RequestId, true);

                //#endregion
            }
            else
            {
                if (_requestService.GetRequestStatus(model.RequestId) == RequestData.TransferOrderFinalStatus)
                {
                    return Json(new { success = false, message = "تم الموافقة من قبل علي هذا الطلب" });
                }

                result = _requestService.Request_AddRequestTransferOrder(12, model.RequestId, UserName, UserId, IPAddress, model.TransferOrderHeaderTypeVm.ObjectToDataTable(), model.TransferOrderDetailsTypes.ListToDataTable());
                result.STATUS = true;

                var oldHeader = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.TransferOrderHeaderRequestDef).Select(s => s.RequestContent).FirstOrDefault();

                var detail = _requestService.GetAll().AsQueryable()
                    .Where(x => x.RequestId == model.RequestId && x.RequestDefId == RequestData.TransferOrderDetailRequestDef).Select(s => s.RequestContent).ToList();
                var oldDetail = $"[{String.Join(",", detail)}]";

                _logService.AddLog(LogData.TransferOrderHeadersRequest, oldHeader, SerializeObject(model.TransferOrderHeaderTypeVm), model.RequestId);
                _logService.AddLog(LogData.TransferOrderDetailsRequest, oldDetail, SerializeObject(model.TransferOrderDetailsTypes), model.RequestId);

                //#region Add New TransferOrderRequest Notification 

                //foreach (var user in notifiedUsers)
                //{
                //    notificationDet = new NotificationDetailDto
                //    {
                //        Body = "تم تعديل بيانات طلب شراء من فرع " + FromBranchName + " إلى فرع " + ToBranchName + " برقم " + model.RequestId + " بواسطة  " + UserName,
                //        ToBranchId = model.TransferOrderHeaderTypeVm.ToBranchId,
                //        FromBranchId = model.TransferOrderHeaderTypeVm.FromBranchId,
                //        NotificationDefId = NotifactionDefs.EditTransferOrderRequest,
                //        Subject = NotificationSubjects.EditTransferOrderRequest,
                //        RedirectUrl = NotificationRedirectPage.Approvals,
                //        NotificationStatusId = 1,
                //        UserId = user,
                //        IsAdd = false
                //    };
                //    notificationsList.Add(notificationDet);
                //}
                //notifyModel = _notificationDetailService.InsertNewNotification(notificationsList, UserName, IPAddress, result.RequestId, false);

                //#endregion
            }
            //var notifcationsCount = _notificationDetailService.GetUserNotificationsCount(UserId);
            return Json(new
            {
                success = result.STATUS,
                message = result.MESSAGE,
                //notificationsList = notifyModel
            });
        }

        //بتجيب الفروع المتاح التحويل اليها
        public IActionResult GetToBranches(int id)
        {
            var branches = _branchService.GetAll().AsQueryable().Where(x => x.BaseId != 0 && x.BaseId != id).ToList();
            return Json(new { data = branches.Select(x => new { BaseId = x.BaseId, NameArab = x.Name_Arab }) });

        }

        // بنتأكد هل فيه داتا فى التمب و لا لأ
        public IActionResult CheckIfTempExist()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var count = _dataTempService.GetTempCount(TransactionTypeData.Transfer, userId);
            var result = count > 0;
            return Json(new { exist = result });
        }


        // حذف طلب تحويل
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

                return Json(new { success = false, message = "طلب امر التحويل مربوط عليه بيانات أخري" });
            }
            return Json(new { success = true, message = "تم الحذف بنجاح" });
        }


        // بتحفظ التمب
        [HttpPost]
        public IActionResult SendTemp(DataTempSend data)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            _dataTempService.PostTemp(TransactionTypeData.Transfer, userId, data.Header, data.Detail, data.TempOrder, data.IsUpdate, userName, iPAddress);
            return Ok();
        }

        // بتحذف حاجة معينة من التمب الخاص بطلبات الشراء
        [HttpPost]
        public IActionResult RemoveTemp(int tempOrder)
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.DeleteTemp(TransactionTypeData.Transfer, userId, tempOrder);
            return Ok();
        }

        // بتحذف التمب بالكامل الخاص بطلبات الشراء
        [HttpPost]
        public IActionResult ClearTempData()
        {
            var userId = HttpContext.Session.GetString("UserId");
            _dataTempService.ClearTempData(TransactionTypeData.Transfer, userId);
            return Ok();
        }
        public Dictionary<(int itemId, int branchId), decimal> GetItemBalanceValue(List<int> itemIds, int[] branchIds)
        {
            var results = new Dictionary<(int, int), decimal>();

            foreach (var itemId in itemIds)
            {
                foreach (var branchId in branchIds)
                {
                    var openingBalance = _itemBalanceService.GetItemOpenBalance(itemId, branchId);
                    var transactions = _itemBalanceService.ItemTransactionSheet(itemId, DateTime.MinValue, DateTime.MaxValue, branchId);
                    var lastBalance = transactions.LastOrDefault()?.Balance;
                    results[(itemId, branchId)] = lastBalance ?? openingBalance;
                }
            }

            return results;
        }
    }
}
