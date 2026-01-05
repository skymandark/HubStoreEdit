using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class StockInDetailService : BaseService<StockInDetail>, IStockInDetailService
    {
        private readonly IRepository<StockInDetail> _repository;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IRequestService _requestService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IBranchService _branchService;
        private readonly ISectionService _sectionService;
        //private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IVendorService _vendorService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IItemPackageService _itemPackageService;

        public StockInDetailService(IRepository<StockInDetail> repository, IStockInHeaderService stockInHeaderService,
            IBranchService branchService,
            IItemService itemService,
            IPackageService packageService,
            IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService
            , IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService
            , IPurchaseOrderHeaderService purchaseOrderHeaderService
            , IPurchaseOrderDetailsService purchaseOrderDetailsService, IRequestService requestService, ISectionService sectionService, IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService, IVendorService vendorService, IMainItemService mainItemService, ISubItemService subItemService , IItemPackageService itemPackageService) : base(
            repository)
        {
            _itemPackageService = itemPackageService;
            _vendorService = vendorService;
            _subItemService = subItemService;
            _mainItemService = mainItemService;
            _stockOutDetailService = stockOutDetailService;
            _stockOutHeaderService = stockOutHeaderService;
            //_transferOrderHeaderService = transferOrderHeaderService;
            _sectionService = sectionService;
            _branchService = branchService;
            _repository = repository;
            _stockInHeaderService = stockInHeaderService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _requestService = requestService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _itemService = itemService;
            _packageService = packageService;
            _stockInHeaderService = stockInHeaderService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
        }


        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public SuccessMessageDto AddNewStock(List<PoDetailForStockIn> poDetailForStock, string userName,
        //    string ipAddress)
        //{
        //    var model = new SuccessMessageDto();


        //    var stockInId = _stockInHeaderService.GetMaxId();
        //    var orderHeader = _purchaseOrderHeaderService.GetAll()
        //        .AsQueryable().FirstOrDefault(x =>
        //            x.BaseId == poDetailForStock.Select(s => s.PurchaseOrderId).FirstOrDefault());

        //    var orderDetail = _purchaseOrderDetailsService.GetAll().AsQueryable()
        //        .Where(x => x.PurchaseOrderId == poDetailForStock.Select(s => s.PurchaseOrderId).FirstOrDefault())
        //        .AsQueryable().ToList();

        //    var stockInIdModel = poDetailForStock.Select(x => x.StockInId).FirstOrDefault();
        //    if (stockInIdModel == 0)
        //    {
        //        var header = new StockInHeader()
        //        {
        //            BaseId = stockInId,
        //            PurchaseOrderId = poDetailForStock.Select(x => x.PurchaseOrderId).FirstOrDefault(),
        //            SupplierId = orderHeader.SupplierId,
        //            BranchId = orderHeader.BranchId,
        //            BranchStockId = orderHeader.BranchStockId,
        //            EntryDate = DateTime.Now,
        //            DocDate = poDetailForStock.Select(x => x.DocDate).FirstOrDefault(),
        //            IsDeleted = false,
        //            ActionDate = DateTime.Now,
        //            ActionType = "I",
        //            Hide = false,
        //            UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";")
        //        };

        //        _stockInHeaderService.Insert(header);

        //        var serial = 1;
        //        foreach (var item in poDetailForStock)
        //        {
        //            var detail = new StockInDetail()
        //            {
        //                BaseId = _repository.GetMaxId(),
        //                StockInId = stockInId,
        //                PurchaseOrderQuantity = item.PurchaseOrderQuantity,
        //                QuantityReceived = item.QuantityReceived,
        //                BonusQuantity = item.BonusQuantity,
        //                RemarksArab = item.RemarksArab,
        //                ItemId = item.ItemId,
        //                //PackageId = orderDetail.Where(x => x.ItemId == item.ItemId).Select(s => s.PackageId) ---------------->> fuck area
        //                //    .FirstOrDefault(),
        //                //BadComment = item.BadComment,
        //                //BadQuantity = item.BadQuantity,
        //                BonusReceived = item.BonusReceived,
        //                BonusComment = item.BonusComment,
        //                //RejectComment = item.RejectComment,
        //                //RejectedQuantity = item.RejectedQuantity,
        //                ExpireDate = item.ExpireDate,
        //                BonusExpireDate = item.BonusExpireDate,
        //                ActionDate = DateTime.Now,
        //                ActionType = "I",
        //                Hide = false,
        //                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
        //                Serial = serial
        //            };
        //            _repository.Insert(detail);
        //            _repository.SaveChanges();
        //            serial++;
        //        }

        //        foreach (var item in poDetailForStock.Distinct())
        //        {
        //            var myDetail = orderDetail.FirstOrDefault(x => x.ItemId == item.ItemId);

        //            var myItemQuantity = _repository.GetAll().AsQueryable().Where(x =>
        //                x.ItemId == item.ItemId && x.StockInHeader.PurchaseOrderId == item.PurchaseOrderId &&
        //                x.StockInHeader.IsDeleted == false).Sum(s => s.QuantityReceived);

        //            var myItemQuantityBonus = _repository.GetAll().AsQueryable().Where(x =>
        //                x.ItemId == item.ItemId && x.StockInHeader.PurchaseOrderId == item.PurchaseOrderId &&
        //                x.StockInHeader.IsDeleted == false).Sum(s => s.BonusReceived);

        //            if (myDetail != null)
        //            {
        //                myDetail.InQuantity = myItemQuantity;
        //                myDetail.InQuantityBonus = myItemQuantityBonus;
        //                _purchaseOrderDetailsService.Update(myDetail);
        //            }
        //        }

        //        model.Message = " تم اضافة أمر الإستلام بنجاح";
        //        model.Success = true;
        //    }
        //    else
        //    {
        //        var stockInDetailDb = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInIdModel)
        //            .ToList();
        //        if (stockInDetailDb.Any())
        //        {
        //            _repository.DeleteRange(stockInDetailDb);
        //            _repository.SaveChanges();
        //        }

        //        var serial = 1;
        //        foreach (var item in poDetailForStock)
        //        {
        //            var detail = new StockInDetail()
        //            {
        //                BaseId = _repository.GetMaxId(),
        //                StockInId = stockInIdModel,
        //                PurchaseOrderQuantity = item.PurchaseOrderQuantity,
        //                QuantityReceived = item.QuantityReceived,
        //                BonusQuantity = item.BonusQuantity,
        //                RemarksArab = item.RemarksArab,
        //                ItemId = item.ItemId,
        //                //PackageId = orderDetail.Where(x => x.ItemId == item.ItemId).Select(s => s.PackageId) ----------->> fuck area
        //                //    .FirstOrDefault(),
        //                //BadComment = item.BadComment,
        //                //BadQuantity = item.BadQuantity,
        //                BonusReceived = item.BonusReceived,
        //                BonusComment = item.BonusComment,
        //                //RejectComment = item.RejectComment,
        //                //RejectedQuantity = item.RejectedQuantity,
        //                ExpireDate = item.ExpireDate,
        //                BonusExpireDate = item.BonusExpireDate,
        //                ActionDate = DateTime.Now,
        //                ActionType = "I",
        //                Hide = false,
        //                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
        //                Serial = serial
        //            };
        //            _repository.Insert(detail);
        //            _repository.SaveChanges();
        //            serial++;
        //        }

        //        foreach (var item in poDetailForStock.Distinct())
        //        {
        //            var myDetail = orderDetail.FirstOrDefault(x => x.ItemId == item.ItemId);

        //            var myItemQuantity = _repository.GetAll().AsQueryable().Where(x =>
        //                x.ItemId == item.ItemId && x.StockInHeader.PurchaseOrderId == item.PurchaseOrderId &&
        //                x.StockInHeader.IsDeleted == false).Sum(s => s.QuantityReceived);

        //            var myItemQuantityBonus = _repository.GetAll().AsQueryable().Where(x =>
        //                x.ItemId == item.ItemId && x.StockInHeader.PurchaseOrderId == item.PurchaseOrderId &&
        //                x.StockInHeader.IsDeleted == false).Sum(s => s.BonusReceived);

        //            if (myDetail != null)
        //            {
        //                myDetail.InQuantity = myItemQuantity;
        //                myDetail.InQuantityBonus = myItemQuantityBonus;
        //                _purchaseOrderDetailsService.Update(myDetail);
        //            }
        //        }

        //        model.Message = " تم تعديل أمر الإستلام بنجاح";
        //        model.Success = true;
        //    }

        //    return model;
        //}

        public List<PoDetailForStockIn> ReadPurchaseOrder(int purchaseOrderId, int stockInId)
        {
            if (stockInId == 0)
            {
                var purchaseOrderDetail = _purchaseOrderDetailsService.GetAll().AsQueryable()
                    .Where(x => x.PurchaseOrderId == purchaseOrderId).Select(x => new PoDetailForStockIn()
                    {
                        StockInId = 0,
                        ItemId = x.ItemId,
                        ItemName = x.Item.NameArab,
                        ItemNameEng = x.Item.NameEng,
                        PurchaseOrderId = x.PurchaseOrderId,
                        InQuantity = x.InQuantity,
                        Serial = x.Serial,
                        PurchaseOrderQuantity = x.InQuantity.Value == 0
                            ? Convert.ToInt32(x.Quantity)
                            : (Convert.ToInt32(x.Quantity) - Convert.ToInt32(x.InQuantity)),
                        QuantityReceived = 0,
                        ExpireDate = DateTime.Now.Date,
                        BonusExpireDate = DateTime.Now.Date,
                        RemarksArab = "",
                        RejectedQuantity = 0,
                        RejectComment = "",
                        BadQuantity = 0,
                        BadComment = "",
                        BonusQuantity = x.InQuantityBonus.Value == 0
                            ? Convert.ToInt32(x.BonusQuantity)
                            : (Convert.ToInt32(x.BonusQuantity) - Convert.ToInt32(x.InQuantityBonus)),
                        BonusReceived = 0,
                        BonusComment = "",
                        DocDate = DateTime.Now.Date
                    }).ToList();
                return purchaseOrderDetail;
            }
            else
            {
                var stockInDetail = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInId).Select(x =>
                    new PoDetailForStockIn()
                    {
                        StockInId = x.StockInId,
                        ItemId = x.ItemId,
                        ItemName = x.Item.NameArab,
                        ItemNameEng = x.Item.NameEng,
                        PurchaseOrderId = x.StockInHeader.PurchaseOrderId,
                        Serial = x.Serial,
                        PurchaseOrderQuantity = x.PurchaseOrderQuantity,
                        QuantityReceived = x.QuantityReceived,
                        ExpireDate = x.ExpireDate,
                        BonusExpireDate = x.BonusExpireDate,
                        RemarksArab = x.RemarksArab,
                        //RejectedQuantity = x.RejectedQuantity,
                        //RejectComment = x.RejectComment,
                        //BadQuantity = x.BadQuantity,
                        //BadComment = x.BadComment,
                        BonusQuantity = x.BonusQuantity,
                        BonusReceived = x.BonusReceived,
                        BonusComment = x.BonusComment,
                        DocDate = x.StockInHeader.DocDate
                    }).ToList();
                return stockInDetail;
            }
        }

        public List<PoDetailForStockIn> ReadPurchaseOrder(int stockInId)
        {
            throw new NotImplementedException();
        }

        //public List<PoDetailForStockIn> ReadPurchaseOrder(int stockInId)
        //{
        //    var stockInDetail = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInId).Select(x => new PoDetailForStockIn()
        //    {
        //        BaseId = x.BaseId,
        //        StockInId = x.StockInId,
        //        ItemId = x.ItemId,
        //        ItemName = x.Item.NameArab,
        //        PurchaseOrderId = x.StockInHeader.PurchaseOrderId,
        //        Serial = x.Serial,
        //        PurchaseOrderQuantity = x.PurchaseOrderQuantity,
        //        QuantityReceived = x.QuantityReceived,
        //        ExpireDate = x.ExpireDate,
        //        BonusExpireDate = x.BonusExpireDate,
        //        RemarksArab = x.RemarksArab,
        //        //RejectedQuantity = x.RejectedQuantity,
        //        //RejectComment = x.RejectComment,
        //        //BadQuantity = x.BadQuantity,
        //        //BadComment = x.BadComment,
        //        BonusQuantity = x.BonusQuantity,
        //        BonusReceived = x.BonusReceived,
        //        BonusComment = x.BonusComment,
        //        DocDate = x.StockInHeader.DocDate
        //    }).ToList();
        //    return stockInDetail;
        //}

        public List<PoDetailIStockIn> GetPoDetailForStockIns(int purchaseOrderId, string userId)
        {
            #region GetPendingRequestsStockIn

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                (x.Step == 6 || x.Step == 10) && (x.Status == 8 || x.Status == 16) && x.UserId == userId &&
                (x.RequestDefId == 3 || x.RequestDefId == 4 || x.RequestDefId == 7 || x.RequestDefId == 8)).ToList();


            var stockHeaders = new List<StockInHeader>();
            var stockDetails = new List<StockInDetail>();
            var poReturnHeaders = new List<PurchaseOrderReturnHeader>();
            var poReturnDetails = new List<PurchaseOrderReturnDetail>();

            foreach (var item in req)
            {
                if (item.RequestDefId == 3)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockInHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 4)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockInDetail>(item.RequestContent);
                    stockDetail.StockInId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }

                if (item.RequestDefId == 7)
                {
                    var poReturnHeader = JsonConvert.DeserializeObject<PurchaseOrderReturnHeader>(item.RequestContent);
                    poReturnHeader.BaseId = item.RequestId;
                    poReturnHeaders.Add(poReturnHeader);
                }

                if (item.RequestDefId == 8)
                {
                    var poReturnDetail = JsonConvert.DeserializeObject<PurchaseOrderReturnDetail>(item.RequestContent);
                    poReturnDetail.PoReturnId = item.RequestId;
                    poReturnDetails.Add(poReturnDetail);
                }
            }

            var models = from stock in ((from head in poReturnHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                                         join detail in poReturnDetails on head.BaseId equals detail.PoReturnId
                                         select new { ItemId = detail.ItemId, Quantity = detail.Quantity }).Union(
                    from head in stockHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                    join detail in stockDetails on head.BaseId equals detail.StockInId
                    select new { ItemId = detail.ItemId, Quantity = detail.QuantityReceived }))
                         group new { stock } by new { stock.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             QuantityReceived = g.Sum(x => x.stock.Quantity.GetValueOrDefault())
                         };

            #endregion

            // get current purchase order with items and packages data

            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join section in _sectionService.GetAll().AsQueryable() on itm.SectionId equals section.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId  //----------->> fuck area
                     join branch in _branchService.GetAll().AsQueryable() on ph.BranchId equals branch.BaseId
                      where ph.BaseId == purchaseOrderId
                      select new
                      {

                          ReceiptId = ph.ReceiptId,
                          PurachaseOrderId = ph.ReceiptTypeId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //----------->> fuck area
                          PackageName = pack.NameArab, //----------->> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          MainDiscountValue = pd.MainDiscountValue,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          TotalPrice = pd.TotalPrice,
                          NoVat = branch.BranchClassificationId == 2 ? true : itm.NoVat,
                          IsExpired = (itm.SectionId == 3 || itm.SectionId == 5 || itm.SectionId == 14 || itm.SectionId == 15) ? true : itm.IsExpired,
                          IsBatched = (itm.SectionId == 3 || itm.SectionId == 5 || itm.SectionId == 14 || itm.SectionId == 15) ? true : itm.IsBatched
                      };


            // get previous stokin for the current purchase order

            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived)
                       };


            // get the purchase order returns of the current purchase order
            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD
                            .PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };


            // join all above to get the return model

            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           where Convert.ToInt32(poList.Quantity)
                                 - (stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                 - (prevReq == null ? 0 : Convert.ToInt32(prevReq.QuantityReceived)) > 0 || poList.BounceQuantity > 0
                           select new PoDetailIStockIn()
                           {
                               ReceiptId = poList.ReceiptId,
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               BonusQuantity = poList.BounceQuantity,
                               BonusReceived = (poList.BounceQuantity -
                                                (stInList == null ? 0 : stInList.BounceQuantity) >= 0)
                                   ? poList.BounceQuantity - (stInList == null ? 0 : stInList.BounceQuantity)
                                   : 0,
                               ReturnQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               PreviousQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------->> fuck area
                               PackageName = poList.PackageName, //----------->> fuck area
                               ExpireDate = null,
                               BonusExpireDate = null,
                               BonusComment = null,
                               QuantityReceived = Convert.ToInt32(poList.Quantity)
                                                  - (stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                                  - (prevReq == null ? 0 : Convert.ToInt32(prevReq.QuantityReceived))
                                                  - (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity)),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.QuantityReceived,
                               Price = poList.Price,
                               ConsumerPrice = poList.Price,
                               MainDiscountValue = poList.MainDiscountValue,
                               MainDiscountPercent = poList.MainDiscountPercent,
                               AddedDiscountPercent = poList.AddedDiscountPercent,
                               AddedDiscountValue = poList.AddedDiscountValue,
                               NetValue = poList.NetValue,
                               VatValue = poList.VatValue,
                               TotalValue = poList.TotalValue,
                               TotalPrice = poList.TotalPrice,
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               IsBatched = poList.IsBatched,
                               IsExpired = poList.IsExpired,
                               PrevBonusQuantity = poList.BounceQuantity.GetValueOrDefault() - ((poList.BounceQuantity.GetValueOrDefault() -
                                                (stInList == null ? 0 : stInList.BounceQuantity.GetValueOrDefault()) >= 0)
                                   ? poList.BounceQuantity.GetValueOrDefault() - (stInList == null ? 0 : stInList.BounceQuantity.GetValueOrDefault())
                                   : 0)
                           };

            return dataForm.ToList();
        }

        public List<PoDetailIStockIn> GetPoDetailForEditStockIn(int purchaseOrderId, int requestId, string userId)
        {
            #region GetPendingRequestsStockIn

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                (x.Step == 6 || x.Step == 10) && (x.Status == 8 || x.Status == 16) && x.UserId == userId &&
                (x.RequestDefId == 3 || x.RequestDefId == 4 || x.RequestDefId == 7 || x.RequestDefId == 8) &&
                x.RequestId != requestId).ToList();


            var stockHeaders = new List<StockInHeader>();
            var stockDetails = new List<StockInDetail>();
            var poReturnHeaders = new List<PurchaseOrderReturnHeader>();
            var poReturnDetails = new List<PurchaseOrderReturnDetail>();

            foreach (var item in req)
            {
                if (item.RequestDefId == 3)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockInHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 4)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockInDetail>(item.RequestContent);
                    stockDetail.StockInId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }

                if (item.RequestDefId == 7)
                {
                    var poReturnHeader = JsonConvert.DeserializeObject<PurchaseOrderReturnHeader>(item.RequestContent);
                    poReturnHeader.BaseId = item.RequestId;
                    poReturnHeaders.Add(poReturnHeader);
                }

                if (item.RequestDefId == 8)
                {
                    var poReturnDetail = JsonConvert.DeserializeObject<PurchaseOrderReturnDetail>(item.RequestContent);
                    poReturnDetail.PoReturnId = item.RequestId;
                    poReturnDetails.Add(poReturnDetail);
                }
            }

            var models = from stock in ((from head in poReturnHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                                         join detail in poReturnDetails on head.BaseId equals detail.PoReturnId
                                         select new { ItemId = detail.ItemId, Quantity = detail.Quantity }).Union(
                    from head in stockHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                    join detail in stockDetails on head.BaseId equals detail.StockInId
                    select new { ItemId = detail.ItemId, Quantity = detail.QuantityReceived }))
                         group new { stock } by new { stock.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             QuantityReceived = g.Sum(x => x.stock.Quantity.GetValueOrDefault())
                         };

            #endregion


            // get current request
            var requestDetails = _requestService.Request_GetRequest(requestId, 4)
                .ToCollection<StockInDetailsRequestVm>().AsEnumerable();

            var reqD = from rq in requestDetails
                       group new { rq } by new { rq.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.rq.QuantityReceived.GetValueOrDefault()),
                           BounceQuantity = g.Sum(r => r.rq.BonusReceived)
                       };


            // get current purchase order with items and packages data
            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //----------->> fuck area
                     where ph.BaseId == purchaseOrderId
                      join branch in _branchService.GetAll().AsQueryable() on ph.BranchId equals branch.BaseId
                      where ph.BaseId == purchaseOrderId
                      select new
                      {

                          ReceiptId = ph.ReceiptId,
                          PurachaseOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //----------->> fuck area
                          PackageName = pack.NameArab, //----------->> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          MainDiscountValue = pd.MainDiscountValue,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          TotalPrice = pd.TotalPrice,
                          NoVat = branch.BranchClassificationId == 2 ? true : itm.NoVat,
                          IsExpired = itm.IsExpired,
                          IsBatched = itm.IsBatched
                      };


            // get previous stokin for the current purchase order

            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived)
                       };


            // get the purchase order returns of the current purchase order
            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD
                            .PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };


            // join all above to get the return model

            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from r in reqD.AsEnumerable().Where(rD => rD.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           where Convert.ToInt32(poList.Quantity)
                                 - (stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                 - (prevReq == null ? 0 : Convert.ToInt32(prevReq.QuantityReceived)) > 0
                           select new PoDetailIStockIn()
                           {
                               ReceiptId = poList.ReceiptId,
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               BonusQuantity = poList.BounceQuantity,
                               BonusReceived = (poList.BounceQuantity
                                                - (stInList == null ? 0 : stInList.BounceQuantity) -
                                                (r == null ? 0 : r.BounceQuantity) >= 0)
                                   ? (poList.BounceQuantity - (stInList == null ? 0 : stInList.BounceQuantity)
                                                            - (r == null ? 0 : r.BounceQuantity))
                                   : 0,
                               ReturnQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               PreviousQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------->> fuck area
                               PackageName = poList.PackageName, //----------->> fuck area
                               ExpireDate = null,
                               BonusExpireDate = null,
                               BonusComment = null,
                               QuantityReceived = Convert.ToInt32(poList.Quantity)
                                                  - (stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                                  - (r == null ? 0 : Convert.ToInt32(r.Quantity))
                                                  - (prevReq == null ? 0 : Convert.ToInt32(prevReq.QuantityReceived)),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.QuantityReceived,
                               Price = poList.Price,
                               ConsumerPrice = poList.Price,
                               MainDiscountValue = poList.MainDiscountValue,
                               MainDiscountPercent = poList.MainDiscountPercent,
                               AddedDiscountPercent = poList.AddedDiscountPercent,
                               AddedDiscountValue = poList.AddedDiscountValue,
                               NetValue = poList.NetValue,
                               VatValue = poList.VatValue,
                               TotalValue = poList.TotalValue,
                               TotalPrice = poList.TotalPrice,
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               IsBatched = poList.IsBatched,
                               IsExpired = poList.IsExpired,
                               PrevBonusQuantity = poList.BounceQuantity.GetValueOrDefault() - ((poList.BounceQuantity.GetValueOrDefault() -
                                                (stInList == null ? 0 : stInList.BounceQuantity.GetValueOrDefault()) >= 0)
                                   ? poList.BounceQuantity.GetValueOrDefault() - (stInList == null ? 0 : stInList.BounceQuantity.GetValueOrDefault())
                                   : 0)
                           };


            //var modelList = new List<PoDetailIStockIn>();
            //foreach (var item in dateFromDb)
            //{
            //    var model = new PoDetailIStockIn();
            //    model.ItemId = item.Key.ItemId;
            //    model.PurchaseOrderQuantity = (int)item.Select(x => x.po.Quantity).FirstOrDefault();
            //    model.ItemName = item.Select(x => x.myItem.NameArab).FirstOrDefault();
            //    model.PurchaseOrderId = item.Key.PurchaseOrderId;

            //    var prevRequestQty = item.Select(x => x.prevRequest).FirstOrDefault() != null ? item.Where(x => x.prevRequest.ItemId == model.ItemId).Select(s => s.prevRequest.QuantityReceived).Distinct().Sum() : 0;

            //    model.BonusQuantity = item.Key.BonusQuantity;

            //    var bonusQuantityReceivedSum = item.Select(x => x.stockIn).FirstOrDefault() == null ? 0 : item.Select(x => x.stockIn).Distinct(x => x.StockInId).Where(a => stockInHeader.Any(a2 => a2.BaseId == a.StockInId) && a.ItemId == model.ItemId).Select(w => w.BonusReceived).Sum();

            //    model.BonusReceived = item.Select(x=>x.request).FirstOrDefault() == null ?  bonusQuantityReceivedSum : item.Select(x => x.request.BonusReceived).FirstOrDefault();

            //    var returnQuantitySum = item.Select(x => x.returnPo).FirstOrDefault() == null ? 0 : item.Select(x => x.returnPo).Distinct(x => x.PoReturnId).Where(a => returnInHeader.Any(a2 => a2.BaseId == a.PoReturnId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
            //    model.ReturnQuantity = returnQuantitySum;

            //    var previousQuantitySum = item.Select(x => x.stockIn).FirstOrDefault() == null ? 0 : item.Select(x => x.stockIn).Distinct(x => x.StockInId).Where(a => stockInHeader.Any(a2 => a2.BaseId == a.StockInId) && a.ItemId == model.ItemId).Select(w => w.QuantityReceived).Sum();
            //    model.PreviousQuantity = previousQuantitySum;

            //    model.PackageId = item.Key.PackageId;
            //    model.PackageName = item.Select(x => x.package.NameArab).FirstOrDefault();

            //    model.ExpireDate = item.Select(x=>x.request).FirstOrDefault() != null ? item.Select(x => x.request.ExpireDate).FirstOrDefault() : DateTime.Now.Date;

            //    model.BonusExpireDate = item.Select(x => x.request).FirstOrDefault() != null ? item.Select(x => x.request.BonusExpireDate).FirstOrDefault() : DateTime.Now.Date;

            //    model.BonusComment = item.Select(x => x.request).FirstOrDefault() != null ? item.Select(x => x.request.BonusComment).FirstOrDefault() : "";

            //    model.QuantityReceived = item.Select(x => x.request).FirstOrDefault() != null ? item.Select(x => x.request.QuantityReceived).FirstOrDefault() : (int)item.Key.Quantity - returnQuantitySum - previousQuantitySum - prevRequestQty;

            //    //model.QuantityReceived = item.Select(x => x.request).FirstOrDefault() == null ? (int)item.Key.Quantity - returnQuantitySum - previousQuantitySum - prevRequestQty : (item.Select(x => x.request.QuantityReceived).FirstOrDefault() - prevRequestQty) < 0 ? 0 : (item.Select(x => x.request.QuantityReceived).FirstOrDefault() - prevRequestQty);

            //    model.RequestPendingQuantity = prevRequestQty;

            //    if (model.QuantityReceived > 0)
            //    {
            //        modelList.Add(model);
            //    }
            //}

            return dataForm.ToList();
        }


        //Return


        public List<PoDetailInvoice> GetPoDetailForReturn(int purchaseOrderId, string userId)
        {
            #region GetPendingRequestsStockIn

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                (x.Step == 6 || x.Step == 10) && (x.Status == 8 || x.Status == 16) && x.UserId == userId &&
                (x.RequestDefId == 3 || x.RequestDefId == 4 || x.RequestDefId == 7 || x.RequestDefId == 8)).ToList();


            var stockHeaders = new List<StockInHeader>();
            var stockDetails = new List<StockInDetail>();
            var poReturnHeaders = new List<PurchaseOrderReturnHeader>();
            var poReturnDetails = new List<PurchaseOrderReturnDetail>();

            foreach (var item in req)
            {
                if (item.RequestDefId == 3)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockInHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 4)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockInDetail>(item.RequestContent);
                    stockDetail.StockInId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }

                if (item.RequestDefId == 7)
                {
                    var poReturnHeader = JsonConvert.DeserializeObject<PurchaseOrderReturnHeader>(item.RequestContent);
                    poReturnHeader.BaseId = item.RequestId;
                    poReturnHeaders.Add(poReturnHeader);
                }

                if (item.RequestDefId == 8)
                {
                    var poReturnDetail = JsonConvert.DeserializeObject<PurchaseOrderReturnDetail>(item.RequestContent);
                    poReturnDetail.PoReturnId = item.RequestId;
                    poReturnDetails.Add(poReturnDetail);
                }
            }

            var models = from stock in ((from head in poReturnHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                                         join detail in poReturnDetails on head.BaseId equals detail.PoReturnId
                                         select new { ItemId = detail.ItemId, Quantity = detail.Quantity }).Union(
                    from head in stockHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                    join detail in stockDetails on head.BaseId equals detail.StockInId
                    select new { ItemId = detail.ItemId, Quantity = detail.QuantityReceived }))
                         group new { stock } by new { stock.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.stock.Quantity.GetValueOrDefault())
                         };

            #endregion


            // get current purchase order with items and packages data

            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //--------->> fuck area
                      where ph.BaseId == purchaseOrderId
                      select new
                      {
                          PurachaseOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //----------->> fuck area
                          PackageName = pack.NameArab, //----------->> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          MainDiscountValue = pd.MainDiscountValue,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          NoVat = itm.NoVat,
                          TotalPrice = pd.TotalPrice,
                          BonusQuantity = pd.BonusQuantity
                      };


            // get previous stokin for the current purchase order

            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived)
                       };

            // get the purchase order returns of the current purchase order
            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD
                            .PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };


            // join all above to get the return model

            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           where poList.Quantity -
                                 ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                  + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity))
                                  + (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))) > 0
                           select new PoDetailInvoice()
                           {
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               PreviousQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               StockInQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------->> fuck area
                               PackageName = poList.PackageName, //----------->> fuck area
                               Quantity = poList.Quantity -
                                          ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                           + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity))
                                           + (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               //      InvoicePrice = Math.Round(poList.NetValue.GetValueOrDefault() / poList.Quantity, 2),
                               InvoicePrice = poList.Price,
                               AddedDiscountPercent = poList.AddedDiscountPercent.GetValueOrDefault(),
                               PoAddedDiscountValue = poList.AddedDiscountValue.GetValueOrDefault(),
                               PoDiscountValue = poList.MainDiscountValue.GetValueOrDefault(),
                               DiscountPercent = poList.MainDiscountPercent.GetValueOrDefault(),
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               PoTotalPrice = poList.TotalPrice,
                               PoNetValue = poList.NetValue.GetValueOrDefault(),
                               PoVatValue = poList.VatValue.GetValueOrDefault(),
                               PoTotalValue = poList.TotalValue,
                               PoBonusQuantity = poList.BonusQuantity
                           };


            return dataForm.ToList();
        }

        public List<PoDetailInvoice> GetPoDetailForEditReturn(int purchaseOrderId, int requestId, string userId)
        {
            #region GetPendingRequestsStockIn

            var req = _requestService.GetAll().AsQueryable().Where(x =>
                (x.Step == 6 || x.Step == 10) && (x.Status == 8 || x.Status == 16) && x.UserId == userId &&
                (x.RequestDefId == 3 || x.RequestDefId == 4 || x.RequestDefId == 7 || x.RequestDefId == 8) &&
                x.RequestId != requestId).ToList();


            var stockHeaders = new List<StockInHeader>();
            var stockDetails = new List<StockInDetail>();
            var poReturnHeaders = new List<PurchaseOrderReturnHeader>();
            var poReturnDetails = new List<PurchaseOrderReturnDetail>();

            foreach (var item in req)
            {
                if (item.RequestDefId == 3)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockInHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 4)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockInDetail>(item.RequestContent);
                    stockDetail.StockInId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }

                if (item.RequestDefId == 7)
                {
                    var poReturnHeader = JsonConvert.DeserializeObject<PurchaseOrderReturnHeader>(item.RequestContent);
                    poReturnHeader.BaseId = item.RequestId;
                    poReturnHeaders.Add(poReturnHeader);
                }

                if (item.RequestDefId == 8)
                {
                    var poReturnDetail = JsonConvert.DeserializeObject<PurchaseOrderReturnDetail>(item.RequestContent);
                    poReturnDetail.PoReturnId = item.RequestId;
                    poReturnDetails.Add(poReturnDetail);
                }
            }

            var models = from stock in ((from head in poReturnHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                                         join detail in poReturnDetails on head.BaseId equals detail.PoReturnId
                                         select new { ItemId = detail.ItemId, Quantity = detail.Quantity }).Union(
                    from head in stockHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                    join detail in stockDetails on head.BaseId equals detail.StockInId
                    select new { ItemId = detail.ItemId, Quantity = detail.QuantityReceived }))
                         group new { stock } by new { stock.ItemId }
                into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.stock.Quantity.GetValueOrDefault())
                         };

            #endregion


            var requestDetails = _requestService.Request_GetRequest(requestId, 8)
                .ToCollection<SupplierInvoiceDetailVm>().AsEnumerable();

            var reqD = from rq in requestDetails
                       group new { rq } by new { rq.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.rq.Quantity.GetValueOrDefault())
                       };

            // get current purchase order with items and packages data

            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //------>> fuck area
                      where ph.BaseId == purchaseOrderId
                      select new
                      {
                          PurachaseOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //----------->> fuck area
                          PackageName = pack.NameArab, //----------->> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          MainDiscountValue = pd.MainDiscountValue,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          NoVat = itm.NoVat,
                          TotalPrice = pd.TotalPrice,
                          BonusQuantity = pd.BonusQuantity
                      };


            // get previous stokin for the current purchase order

            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived)
                       };

            // get the purchase order returns of the current purchase order
            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD
                            .PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };

            // join all above to get the return model

            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           from r in reqD.AsEnumerable().Where(ret => ret.ItemId == poList.ItemId).DefaultIfEmpty()
                           where poList.Quantity -
                                 ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                  + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity))
                                  + (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))) > 0
                           from rq in requestDetails.AsEnumerable().Where(rq => rq.ItemId == poList.ItemId).DefaultIfEmpty()
                           select new PoDetailInvoice()
                           {
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               PreviousQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               StockInQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------->> fuck area
                               PackageName = poList.PackageName, //----------->> fuck area
                               Quantity = (r == null
                                   ? (poList.Quantity -
                                      ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                       + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity))
                                       + (prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))))
                                   : Convert.ToInt32(r.Quantity)),
                               InvoiceQuantity = (r == null ? 0 : Convert.ToInt32(r.Quantity)),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               InvoicePrice = poList.Price,
                               AddedDiscountPercent = poList.AddedDiscountPercent.GetValueOrDefault(),
                               PoAddedDiscountValue = poList.AddedDiscountValue.GetValueOrDefault(),
                               PoDiscountValue = poList.MainDiscountValue.GetValueOrDefault(),
                               DiscountPercent = poList.MainDiscountPercent.GetValueOrDefault(),
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               PoTotalPrice = poList.TotalPrice,
                               PoNetValue = poList.NetValue.GetValueOrDefault(),
                               PoVatValue = poList.VatValue.GetValueOrDefault(),
                               PoTotalValue = poList.TotalValue,
                               PoBonusQuantity = poList.BonusQuantity,
                               AddEditRow = rq == null ? false : true
                               //AddedDiscountValue = rq ==null ? 0 : rq.AddedDiscountValue ,
                               //DiscountValue = rq == null ? 0 : rq.DiscountValue,
                               //NetValue = rq == null ? 0 : rq.NetValue,
                               //TotalPrice = rq == null ? 0 : rq.TotalPrice,
                               //TotalValue = rq == null ? 0 : rq.TotalValue,
                               //VatValue = rq == null ? 0 : rq.VatValue
                           };

            return dataForm.ToList();
        }

        public bool IsPoReceivedCompleted(int purchaseOrderId)
        {
            var purchaseOrderQuantity = _purchaseOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.PurchaseOrderId == purchaseOrderId).Select(s => s.Quantity).Sum();


            var stockIn =
                from siHeader in _stockInHeaderService.GetAll().AsQueryable()
                    .Where(x => x.PurchaseOrderId == purchaseOrderId)
                join siDetail in _repository.GetAll().AsQueryable() on siHeader.BaseId equals siDetail.StockInId
                group new { siHeader, siDetail } by new { siHeader.PurchaseOrderId }
                into g
                select new
                {
                    StockInQuantity = g.Sum(x => x.siDetail.QuantityReceived.GetValueOrDefault())
                };

            var poReturn =
                from poReturnHeader in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                    .Where(x => x.PurchaseOrderId == purchaseOrderId)
                join poReturnDetail in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poReturnHeader.BaseId
                    equals poReturnDetail.PoReturnId
                group new { poReturnDetail } by new { poReturnHeader.PurchaseOrderId }
                into g
                select new
                {
                    PoReturnQuantity = g.Sum(x => x.poReturnDetail.Quantity.GetValueOrDefault())
                };

            var stockInAndReturnQuantity = stockIn.Select(x => x.StockInQuantity).FirstOrDefault() + poReturn.Select(x => x.PoReturnQuantity).FirstOrDefault();

            if (purchaseOrderQuantity == stockInAndReturnQuantity)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<StockInDetailsRequestDto> GetStockInRequestDetails(int id)
        {
            var header = _stockInHeaderService.GetRequestHeader(id);
            var details = _requestService.Request_GetRequest(id, 4).ToCollection<StockInDetailsRequestDto>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (
                from stockIn in details
                from item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId) && x.BaseId == stockIn.ItemId)
                from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.ItemPackageId).DefaultIfEmpty()
                from package in _packageService.GetAll().AsQueryable().Where(x => x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                select new StockInDetailsRequestDto
                           {
                               Serial = stockIn.Serial,
                               ItemId = stockIn.ItemId,
                               ItemPackageId = stockIn.ItemPackageId,
                               ExpireDate = stockIn.ExpireDate,
                               PurchaseOrderQuantity = stockIn.PurchaseOrderQuantity,
                               BonusQuantity = stockIn.BonusQuantity,
                               BonusReceived = stockIn.BonusReceived,
                               QuantityReceived = stockIn.QuantityReceived,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab,
                               PurchaseOrderId = header.PurchaseOrderId,
                               ReturnQuantity = stockIn.ReturnQuantity,
                               PreviousQuantity = stockIn.PreviousQuantity,
                               BatchNumber = stockIn.BatchNumber,
                               Price = stockIn.Price,
                               ConsumerPrice = stockIn.ConsumerPrice,
                               AddedDiscountPercent = stockIn.AddedDiscountPercent,
                               AddedDiscountValue = stockIn.AddedDiscountValue,
                               DiscountPercent = stockIn.DiscountPercent,
                               DiscountValue = stockIn.DiscountValue,
                               NetValue = stockIn.NetValue,
                               TotalPrice = stockIn.TotalPrice,
                               TotalValue = stockIn.TotalValue,
                               VatValue = stockIn.VatValue,
                               TransferOrderId = header.TransferOrderId.GetValueOrDefault(),
                               StockOutHeaderId = header.StockOutHeaderId.GetValueOrDefault(),

                           }).ToList();
            return Details;
        }
        public List<StockInDetailsRequestDto> GetDirectStockInRequestDetails(int id)
        {
            var details = _requestService.Request_GetRequest(id, 26).ToCollection<StockInDetailsRequestNewDto>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (
                from stockIn in details
                from item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId) && x.BaseId == stockIn.ItemId)
                from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x => x.BaseId == stockIn.PackageId).DefaultIfEmpty()
                from package in _packageService.GetAll().AsQueryable().Where(x => x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                select new StockInDetailsRequestDto
                           {
                               ItemId = stockIn.ItemId,
                               ItemPackageId = stockIn.PackageId,
                               ExpireDate = stockIn.ExpireDate,
                               PurchaseOrderQuantity = stockIn.PurchaseOrderQuantity,
                               BonusQuantity = stockIn.BonusQuantity,
                               BonusReceived = stockIn.BonusReceived,
                               QuantityReceived = stockIn.QuantityReceived,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab,
                               ReturnQuantity = stockIn.ReturnQuantity,
                               PreviousQuantity = stockIn.PreviousQuantity,
                               BatchNumber = stockIn.BatchNumber,
                               Price = stockIn.Price,
                               ConsumerPrice = stockIn.ConsumerPrice,
                               AddedDiscountPercent = stockIn.AddedDiscountPercent,
                               AddedDiscountValue = stockIn.AddedDiscountValue,
                               DiscountPercent = stockIn.DiscountPercent,
                               DiscountValue = stockIn.DiscountValue,
                               NetValue = stockIn.NetValue,
                               TotalPrice = stockIn.TotalPrice,
                               TotalValue = stockIn.TotalValue,
                               VatValue = stockIn.VatValue
                           }).ToList();
            return Details;
        }

        public List<ItemBarCode> GetBarCodes(int stockInId)
        {
            var purchaseOrderId = _stockInHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockInId)
                .Select(s => s.PurchaseOrderId).FirstOrDefault();
            var data = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInId).Select(s => new ItemBarCodeComponent
            {
                ItemId = s.ItemId,
                ItemQuantity = s.QuantityReceived.GetValueOrDefault() + s.BonusReceived.GetValueOrDefault(),
                PurchaseOrderId = purchaseOrderId,
                ExpireDateMonth = s.ExpireDate != null ? s.ExpireDate.GetValueOrDefault().ToString("MM") : "",
                ExpireDateYear = s.ExpireDate != null ? s.ExpireDate.GetValueOrDefault().ToString("yy") : "",
                ExpireDate = s.ExpireDate != null ? s.ExpireDate.GetValueOrDefault().ToString("MM/yy") : "",
                BatchNumber = s.BatchNumber,
                ItemName = s.Item.NameArab
            }).ToList();

            var barCodeList = new List<ItemBarCode>();

            foreach (var item in data)
            {
                var barCodes = GenerateBarCodes(item.ItemQuantity, item.ItemId, item.ExpireDateMonth,
                    item.ExpireDateYear, item.PurchaseOrderId.GetValueOrDefault());
                foreach (var bar in barCodes)
                {
                    bar.BatchNumber = item.BatchNumber;
                    bar.ExpireDate = item.ExpireDate;
                    bar.ItemName = item.ItemName;
                    bar.CompanyName = CompanyData.Name;
                    barCodeList.Add(bar);
                }
            }

            return barCodeList;
        }

        public List<ItemBarCode> GenerateBarCodes(int quantity, int itemId, string expireDateMonth, string expireDateYear, int purchaseOrderId)
        {
            var barCodeList = new List<ItemBarCode>();
            for (int i = 0; i < quantity; i++)
            {
                var stockInBarCode = new ItemBarCode()
                {
                    BarCode = $"{itemId:D7}" + $"{expireDateMonth}" + $"{expireDateYear}" + $"{purchaseOrderId:D5}",
                    ItemId = itemId
                };
                barCodeList.Add(stockInBarCode);
            }

            return barCodeList;
        }


        public List<PurchaseOrderReturnDetailRequest> GetRequestDetails(int id)
        {
            var details = _requestService.Request_GetRequest(id, 8).ToCollection<PurchaseOrderReturnDetailRequest>()
                .ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (from order in details
                           join item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId)) on order.ItemId
                               equals item.BaseId
                           join package in _packageService.GetAll().AsQueryable() on order.PackageId equals package.BaseId
                           select new PurchaseOrderReturnDetailRequest
                           {
                               ItemId = order.ItemId,
                               PackageId = order.PackageId,
                               Price = order.Price,
                               Quantity = order.Quantity,
                               Remarks = order.Remarks,
                               Serial = order.Serial,
                               Value = order.Value,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab,
                               AddedDiscountPercent = order.AddedDiscountPercent,
                               AddedDiscountValue = order.AddedDiscountValue,
                               ConsumerPrice = order.ConsumerPrice,
                               DiscountPercent = order.DiscountPercent,
                               DiscountValue = order.DiscountValue,
                               NetValue = order.NetValue,
                               VatValue = order.VatValue,
                               PurchaseOrderId = order.PurchaseOrderId,
                               TotalPrice = order.TotalPrice,
                               TotalValue = order.TotalValue
                           }).ToList();
            return Details;
        }

        public bool IsStockInReceivedCompleted(int? purchaseOrderId, List<StockInDetailsRequestVm> modelList,
            string UserId)
        {
            var ItemsList = new List<int>();
            var req = new List<Request>();
            var stockHeaders = new List<StockInHeader>();
            var stockDetails = new List<StockInDetail>();


            req = _requestService.GetAll().AsQueryable().Where(x =>
                    x.Step == 6 && x.Status == 8 && x.UserId == UserId && (x.RequestDefId == 3 || x.RequestDefId == 4))
                .ToList();

            foreach (var item in req)
            {
                if (item.RequestDefId == 3)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockInHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }

                if (item.RequestDefId == 4)
                {
                    var stockDetail = JsonConvert.DeserializeObject<StockInDetail>(item.RequestContent);
                    stockDetail.StockInId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }
            }

            var RequiredStockInDetails = new List<StockInDetail>();

            // كميات تحت التوثيق
            //Get the desired StockHeader from the List
            var RequiredStockIn = stockHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId).FirstOrDefault();

            //Get the Details of the StockHeader from the List
            if (RequiredStockIn != null)
            {
                RequiredStockInDetails = stockDetails.Where(x => x.StockInId == RequiredStockIn.BaseId).ToList();

                if (RequiredStockInDetails.Count() != 0)
                {
                    foreach (var item in RequiredStockInDetails)
                    {
                        ItemsList.Add(item.ItemId);
                    }
                }
            }

            //كميات سابقة
            // get previous stokin for the current purchase order
            var stIn = (from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                        join stockInD in _repository.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                        where stockInH.PurchaseOrderId == purchaseOrderId
                        group new { stockInH, stockInD } by new { stockInD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                            //BounceQuantity = g.Sum(x => x.stockInD.BonusReceived)
                        }).ToList();


            if (stIn.Count() != 0)
            {
                foreach (var item in stIn)
                {
                    ItemsList.Add(item.ItemId);
                }
            }

            // New Quantity
            var NewQuantities = modelList.Select(x => (x.ItemId, x.QuantityReceived, x.PurchaseOrderQuantity)).ToList();

            if (NewQuantities.Count() != 0)
            {
                foreach (var item in NewQuantities)
                {
                    ItemsList.Add(item.ItemId);
                }
            }

            var FilteredIds = ItemsList.Distinct();
            foreach (var ItemId in FilteredIds)
            {
                var TotalItemQty =
                    RequiredStockInDetails.Where(x => x.ItemId == ItemId)
                        .Select(x => x.QuantityReceived.GetValueOrDefault()).FirstOrDefault() +
                    stIn.Where(x => x.ItemId == ItemId).Select(x => x.Quantity.GetValueOrDefault()).FirstOrDefault() +
                    NewQuantities.Where(x => x.ItemId == ItemId).Select(x => x.QuantityReceived).FirstOrDefault();

                var POQty = NewQuantities.Where(x => x.ItemId == ItemId).Select(x => x.PurchaseOrderQuantity)
                    .FirstOrDefault();


                if (TotalItemQty > POQty)
                {
                    return false;
                }
            }

            return true;
        }

        public IQueryable<DailyImportsReportDto> GetDailyImports()
        {
            var data = from stockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.DocDate == DateTime.Now.Date)
                       join stockInDetail in _repository.GetAll().AsQueryable() on stockInHeader.BaseId equals stockInDetail.StockInId
                       join branch in _branchService.GetAll().AsQueryable() on stockInHeader.BranchId equals branch.BaseId
                       join item in _itemService.GetAll().AsQueryable() on stockInDetail.ItemId equals item.BaseId
                       join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
                       join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                       join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                       join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                       group new { stockInHeader, stockInDetail, branch,mainItem,section,subItem,vendor } by new { stockInHeader.BranchId, stockInDetail.ItemId, ItemName = item.NameArab, BranchName = branch.Name_Arab , MainItemId = item.MainItemId,SectionId = item.SectionId,SubItemId = item.SubItemId,VendorId = item.VendorId } into g
                       select new DailyImportsReportDto
                       {
                           ItemId = g.Key.ItemId,
                           ItemName = g.Key.ItemName,
                           BranchId = g.Key.BranchId,
                           BranchName = g.Key.BranchName,
                           ImportedQty = g.Sum(x => x.stockInDetail.QuantityReceived).GetValueOrDefault(),
                           MainItemId = g.Key.MainItemId,
                           SectionId = g.Key.SectionId,
                           SubItemId = g.Key.SubItemId,
                           VendorId = g.Key.VendorId
                       };

            return data;
        }

      
    }

    public class RequestContent
    {
        public string Content { get; set; }
    }
}
