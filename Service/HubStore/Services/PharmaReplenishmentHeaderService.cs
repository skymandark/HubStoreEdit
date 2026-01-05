using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using PowerfulExtensions.Linq;
using static Newtonsoft.Json.JsonConvert;

namespace Service.HubStore.Services
{
    public class PharmaReplenishmentHeaderService : BaseService<PharmaReplenishmentHeader>, IPharmaReplenishmentHeaderService
    {
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IItemService _itemService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        //private readonly ISalesHeaderService _salesHeaderService;
        //private readonly ISalesDetailService _salesDetailService;
        //private readonly ISalesReturnHeaderService _salesReturnHeaderService;
        //private readonly ISalesReturnDetailService _salesReturnDetailService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IPharmaReplenishmentDetailService _replenishmentDetailService;
        private readonly ILogService _logService;

        public PharmaReplenishmentHeaderService(IRepository<PharmaReplenishmentHeader> repository, IItemCurrentBalanceService itemCurrentBalanceService, IItemService itemService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IStockInHeaderService stockInHeaderService, IStockInDetailService stockInDetailService, ISectionService sectionService, IMainItemService mainItemService, ISubItemService subItemService, IPharmaReplenishmentDetailService replenishmentDetailService, ILogService logService) : base(repository)
        {
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _itemService = itemService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            //_salesHeaderService = salesHeaderService;
            //_salesDetailService = salesDetailService;
            //_salesReturnHeaderService = salesReturnHeaderService;
            //_salesReturnDetailService = salesReturnDetailService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _replenishmentDetailService = replenishmentDetailService;
            _logService = logService;
        }

        public IQueryable<ReplenishmentHeaderVm> GetAllReplenishmentHeader()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new ReplenishmentHeaderVm
            {
                ActionDate = Convert.ToDateTime(x.ActionDate),
                RepPeriod = x.RepPeriod,
                AvgToDate = x.AvgToDate,
                AvgFromDate = x.AvgFromDate,
                BaseId = x.BaseId,
                IsDeficient = x.IsDeficient
            });
            return data;
        }

        public ReplenishmentHeaderVm GetReplenishmentHeaderById(int id)
        {
            return GetAllReplenishmentHeader().FirstOrDefault(x => x.BaseId == id);
        }

        public SuccessMessageDto InsertReplenishmentHeader(ReplenishmentVm replenishment, string userName, string ipAddress)
        {
            var result = new SuccessMessageDto();
            //var header = new ReplenishmentHeader()
            //{
            //    BaseId = _repository.GetMaxId(),
            //    ActionDate = DateTime.Now,
            //    ActionType = "I",
            //    AvgFromDate = replenishment.ReplenishmentHeader.AvgFromDate,
            //    AvgToDate = replenishment.ReplenishmentHeader.AvgToDate,
            //    RepPeriod = replenishment.ReplenishmentHeader.RepPeriod,
            //    IsDeficient = replenishment.ReplenishmentHeader.IsDeficient,
            //    Hide = false,
            //    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";")
            //};
            //_repository.Insert(header);
            //_repository.SaveChanges();
            //_logService.AddLog(LogData.ReplenishmentHeaders, null, SerializeObject(header));

            //result.BaseId = header.BaseId;
            result.Success = true;
            return result;
        }

        public SuccessMessageDto UpdateReplenishmentHeader(ReplenishmentVm replenishment, string userName, string ipAddress)
        {
            var result = new SuccessMessageDto();
            var header = _repository.Get(replenishment.ReplenishmentHeader.BaseId);
            var oldHeader = SerializeObject(header);
            if (header != null)
            {
                header.ActionDate = DateTime.Now;
                header.ActionType = "U";
                header.AvgFromDate = replenishment.ReplenishmentHeader.AvgFromDate;
                header.AvgToDate = replenishment.ReplenishmentHeader.AvgToDate;
                header.RepPeriod = replenishment.ReplenishmentHeader.RepPeriod;
                header.IsDeficient = replenishment.ReplenishmentHeader.IsDeficient;
                header.Hide = false;
                header.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                _repository.Update(header);
                _repository.SaveChanges();
                _logService.AddLog(LogData.ReplenishmentHeaders, oldHeader, SerializeObject(header));

                result.BaseId = header.BaseId;
                result.Success = true;
            }
            return result;
        }

        // تم عمل كومت بسبب عدم استخدامها
        //public List<ReplenishmentResult> BuildPurchaseOrderFromReplenishment(ReplenishmentVm replenishment, string userName, string ipAddress)
        //{
        //    var result = new List<ReplenishmentResult>();
        //    var data = replenishment.ReplenishmentDetail.Where(x =>
        //        replenishment.SelectedItems.Any(s => s.ItemId == x.ItemId)).ToList();

        //    var sendData = data.Where(x => x.PurchaseOrderQuantity > 0).ToList();
        //    var dataBySupplier = sendData.GroupBy(x => x.SupplierId)
        //        .Select(s => s.ToList()).ToList();

        //    foreach (var record in dataBySupplier)
        //    {
        //        var resultData = SendPurchaseOrderFromReplenishment(replenishment.ReplenishmentHeader, record, userName, ipAddress);
        //        result.Add(resultData);
        //    }

        //    var header = InsertReplenishmentHeader(replenishment, userName, ipAddress);
        //    _replenishmentDetailService.InsertReplenishmentDetail(replenishment, header.BaseId, userName, ipAddress);
        //    return result.Select(x => { x.ReplenishmentId = header.BaseId; return x; }).ToList();
        //}


        // تم عمل كومت بسبب عدم استخدامها

        //public ReplenishmentResult SendPurchaseOrderFromReplenishment(ReplenishmentHeaderVm header, List<ReplenishmentDetailVm> detail, string userName, string ipAddress)
        //{
        //    var headerId = _purchaseOrderHeaderService.GetMaxId();
        //    var purchaseOrderHeader = new PurchaseOrderHeader()
        //    {
        //        BaseId = headerId,
        //        SupplierId = detail[0].SupplierId.GetValueOrDefault(),
        //        BranchId = 1,
        //        TotalPrice = detail.Sum(x => x.PurchaseOrderQuantity * x.Price),
        //        ActionDate = DateTime.Now,
        //        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
        //        ActionType = "I",
        //        Hide = false,
        //        VatValue = detail.Sum(x => x.VatValue),
        //        TotalValue = detail.Sum(x => x.PurchaseOrderQuantity * x.Price),
        //        TotalDiscount = 0,
        //        TotalAddedDiscount = 0,
        //        NetValue = detail.Sum(x => x.TotalQuantity * x.Price) + detail.Sum(x => x.VatValue),
        //        CreditPayment = true,
        //        DeliveryDate = DateTime.Today,
        //        DocDate = DateTime.Today,
        //        StatusId = 1,
        //        ShipmentTypeId = 1,
        //        EntryDate = DateTime.Now,
        //        Closed = false,
        //        RemarksArab = "أمر شراء من تجديد مخزون"
        //    };
        //    _purchaseOrderHeaderService.Insert(purchaseOrderHeader);
        //    _logService.AddLog(LogData.PurchaseOrderHeaders, null, SerializeObject(purchaseOrderHeader));


        //    var serial = 1;
        //    foreach (var item in detail)
        //    {
        //        var model = new PurchaseOrderDetail()
        //        {
        //            BaseId = _purchaseOrderDetailsService.GetMaxId(),
        //            PurchaseOrderId = headerId,
        //            ItemId = item.ItemId,
        //            TotalPrice = item.PurchaseOrderQuantity * item.Price,
        //            AddedDiscountPercent = 0,
        //            AddedDiscountValue = 0,
        //            MainDiscountPercent = 0,
        //            MainDiscountValue = 0,
        //            NetValue = (item.PurchaseOrderQuantity * item.Price) + item.VatValue,
        //            //PackageId = item.PackageId,-------------------------------------------------<< fuck area
        //            TotalValue = item.PurchaseOrderQuantity * item.Price,
        //            VatValue = item.VatValue,
        //            Quantity = item.PurchaseOrderQuantity,
        //            UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
        //            ActionType = "I",
        //            ActionDate = DateTime.Now,
        //            Hide = false,
        //            BonusQuantity = 0,
        //            Price = item.Price,
        //            Serial = serial,
        //            RemarksArab = "أمر شراء من تجديد مخزون"
        //        };
        //        _purchaseOrderDetailsService.Insert(model);
        //        _logService.AddLog(LogData.PurchaseOrderDetails, null, SerializeObject(model));
        //        serial++;
        //    }

        //    var result = new ReplenishmentResult()
        //    {
        //        PurchaseOrderId = headerId,
        //        TotalValue = purchaseOrderHeader.TotalValue
        //    };

        //    return result;
        //}

        // تم عمل كومت بسبب عدم استخدامها

        //public List<ReplenishmentDataVm> GetReplenishmentData(DateTime fromDate, DateTime toDate, int days, bool isDeficient)
        //{
        //    throw new NotImplementedException();
        //}

        //  public List<ReplenishmentDataVm> GetReplenishmentData(DateTime fromDate, DateTime toDate, int days, bool isDeficient)
        // {
        //        var myCount =
        //           (from group1 in (from salesHeader in _salesHeaderService.GetAll().AsQueryable()
        //                            join salesDetail in _salesDetailService.GetAll().AsQueryable() on salesHeader.BaseId equals salesDetail.SalesId
        //                            where salesHeader.DocDate >= fromDate && salesHeader.DocDate <= toDate &&
        //                                  salesDetail.Exclude == false && salesHeader.DocDate != null
        //                            group new { salesHeader, salesDetail } by new
        //                            { salesDetail.ItemId, salesHeader.DocDate } into g

        //                            select new
        //                            {
        //                                ItemId = g.Key.ItemId,
        //                                DocDate = g.Key.DocDate
        //                            })
        //            group group1 by new { group1.ItemId } into g
        //            select new
        //            {
        //                g.Key.ItemId,
        //                DocDateCount = g.Count()
        //            });

        //        var itemData = (
        //                from item in _itemService.GetAll().AsQueryable().Where(x=>x.Locked == false)
        //                join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
        //                join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
        //                join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
        //                select new
        //                {
        //                    ItemId = item.BaseId,
        //                    PackageId = item.BuyMainPackageId,
        //                    ItemName = item.NameArab,
        //                    NoVat = item.NoVat,
        //                    SectionName = section.SectionName,
        //                    MainItemName = mainItem.MainItemName,
        //                    SubItemName = subItem.SubItemName,
        //                    IsDeficient = item.IsDeficient,
        //                    CustomerPrice = item.CustomerPrice
        //                });


        //        var itemBalance = from itemCurrentBalance in _itemCurrentBalanceService.GetAll().AsQueryable()
        //                          group new { itemCurrentBalance } by new { itemCurrentBalance.ItemId }
        //            into g
        //                          select new
        //                          {
        //                              ItemId = g.Key.ItemId,
        //                              Balance = g.Sum(x => x.itemCurrentBalance.P1Quantity)
        //                          };


        //        var itemPercent =
        //            from salesHeader in _salesHeaderService.GetAll().AsQueryable()
        //            join salesDetail in _salesDetailService.GetAll().AsQueryable() on salesHeader.BaseId equals salesDetail.SalesId
        //            join item in _itemService.GetAll().AsQueryable().Where(x => x.Locked == false) on salesDetail.ItemId equals item.BaseId
        //            join returnHeader in _salesReturnHeaderService.GetAll().AsQueryable() on salesHeader.BaseId equals returnHeader.SalesHeaderId into returnHeaderList
        //            from returnHeader in returnHeaderList.DefaultIfEmpty()
        //            join returnDetail in _salesReturnDetailService.GetAll().AsQueryable() on salesHeader.BaseId equals returnDetail.SalesReturnId into returnDetailList
        //            from returnDetail in returnDetailList.DefaultIfEmpty()
        //            where salesHeader.DocDate >= fromDate && salesHeader.DocDate <= toDate &&
        //                  salesDetail.Exclude == false
        //            group new { item, salesDetail, returnDetail } by new
        //            {
        //                ItemId = salesDetail.ItemId,
        //                ItemP3Count = item.SellSubSubPackageCount ?? 0,
        //                ItemP2Count = item.SellSubPackageCount ?? 0,
        //            } into g
        //            select new
        //            {
        //                ItemId = g.Key.ItemId,
        //                P3Quantity = g.Key.ItemP2Count != 0 && g.Key.ItemP3Count != 0 ? (((decimal)g.Sum(x => x.salesDetail.P3Quantity) - ((decimal)g.Sum(x => x.returnDetail.P3Quantity) != null ? (decimal)g.Sum(x => x.returnDetail.P3Quantity) : 0)) * (1 / (decimal)g.Key.ItemP2Count) * (1 / (decimal)g.Key.ItemP3Count)) : 0,
        //                P2Quantity = g.Key.ItemP2Count != 0 ? (((decimal)g.Sum(x => x.salesDetail.P2Quantity) - ((decimal)g.Sum(x => x.returnDetail.P2Quantity) != null ? (decimal)g.Sum(x => x.returnDetail.P2Quantity) : 0)) * (1 / (decimal)g.Key.ItemP2Count)) : 0,
        //                P1Quantity = ((decimal)g.Sum(x => x.salesDetail.P1Quantity) - ((decimal)g.Sum(x => x.returnDetail.P1Quantity) != null ? (decimal)g.Sum(x => x.returnDetail.P1Quantity) : 0))
        //            };


        //        var OnWayQty =
        //           from PurchaseData in (
        //(from PurchaseOrderDetails in _purchaseOrderDetailsService.GetAll().AsQueryable()
        // join PurchaseOrderHeaders in _purchaseOrderHeaderService.GetAll().AsQueryable() on new { PurchaseOrderId = PurchaseOrderDetails.PurchaseOrderId } equals new { PurchaseOrderId = PurchaseOrderHeaders.BaseId }
        // where
        //  PurchaseOrderHeaders.Closed == false
        // group new { PurchaseOrderDetails, PurchaseOrderHeaders } by new
        // {
        //     PurchaseOrderDetails.ItemId,
        //     PurchaseOrderHeaders.BaseId
        // } into g
        // select new
        // {
        //     PurshID = g.Key.BaseId,
        //     g.Key.ItemId,
        //     ToTBuyQty = (decimal?)g.Sum(p => p.PurchaseOrderDetails.Quantity)
        // }))
        //           join StocInData in (
        //                       (from stockindetails in _stockInDetailService.GetAll().AsQueryable()
        //                        join stockinheaders in _stockInHeaderService.GetAll().AsQueryable() on new { StockInId = stockindetails.StockInId } equals new { StockInId = stockinheaders.BaseId }
        //                        group new { stockinheaders, stockindetails } by new
        //                        {
        //                            PurchaseOrderId=stockinheaders.PurchaseOrderId.GetValueOrDefault(),
        //                            stockindetails.ItemId
        //                        } into g
        //                        select new
        //                        {
        //                            g.Key.PurchaseOrderId,
        //                            g.Key.ItemId,
        //                            ToTStockIn = (int?)g.Sum(p => p.stockindetails.QuantityReceived)
        //                        }))
        //                         on new { PurchaseData.PurshID, PurchaseData.ItemId }
        //                     equals new { PurshID = StocInData.PurchaseOrderId, StocInData.ItemId } into StocInData_join
        //           from StocInData in StocInData_join.DefaultIfEmpty()
        //           group new { PurchaseData, StocInData } by new
        //           {
        //               PurchaseData.ItemId
        //           } into g
        //           select new
        //           {
        //               g.Key.ItemId,
        //               NetQty = (g.Sum(p => ((Decimal?)p.PurchaseData.ToTBuyQty ??
        //                       (Decimal?)0)) - (g.Sum(p => ((Int32?)p.StocInData.ToTStockIn ??
        //                       (Int32?)0))))
        //           };



        //        var priceData =
        //      (
        //          from purchaseOrderHeader in _purchaseOrderHeaderService.GetAll().AsQueryable()
        //          from PurchaseOrderDetail in _purchaseOrderDetailsService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrderHeader.BaseId)
        //          from itemLowPrice in (
        //              (from MinPrice in (
        //                      (from PurchaseOrderDetails in _purchaseOrderDetailsService.GetAll().AsQueryable()
        //                       where
        //                              PurchaseOrderDetails.Quantity != 0
        //                       group PurchaseOrderDetails by new
        //                       {
        //                           PurchaseOrderDetails.ItemId
        //                       }
        //                          into g
        //                       select new
        //                       {
        //                           g.Key.ItemId,
        //                           PR = g.Min(p => p.TotalPrice / p.Quantity)
        //                       }))
        //               select new
        //               {
        //                   MinPrice.ItemId,
        //                   pr0 = MinPrice.PR
        //               }))
        //          where
        //              PurchaseOrderDetail.ItemId == itemLowPrice.ItemId
        //              && (PurchaseOrderDetail.TotalPrice / PurchaseOrderDetail.Quantity) == itemLowPrice.pr0
        //              && PurchaseOrderDetail.Quantity != 0
        //          select new
        //          {
        //              purchaseOrderHeader.SupplierId,
        //              PurchaseOrderDetail.ItemId,
        //              MinPrice = (PurchaseOrderDetail.TotalPrice / PurchaseOrderDetail.Quantity)
        //          }).Distinct();


        //        var finalData = (from myData in itemData.AsQueryable()
        //                         join counting in myCount.AsQueryable() on myData.ItemId equals counting.ItemId
        //                         join balance in itemBalance.AsQueryable() on myData.ItemId equals balance.ItemId
        //                         join percent in itemPercent.AsQueryable() on myData.ItemId equals percent.ItemId
        //                         join onWay in OnWayQty.AsQueryable() on myData.ItemId equals onWay.ItemId
        //                         join price in priceData.AsQueryable() on myData.ItemId equals price.ItemId
        //                         select new ReplenishmentDataVm
        //                         {
        //                             ItemId = myData.ItemId,
        //                             PackageId = myData.PackageId,
        //                             ItemName = myData.ItemName,
        //                             BalanceQuantity = balance.Balance,
        //                             ActualAverage = (percent.P1Quantity + percent.P2Quantity + percent.P3Quantity) / counting.DocDateCount,
        //                             SectionName = myData.SectionName,
        //                             MainItemName = myData.MainItemName,
        //                             SubItemName = myData.SubItemName,
        //                             SupplierId = price.SupplierId,
        //                             NotReceivedQuantity = onWay.NetQty.GetValueOrDefault(),
        //                             Price = price.MinPrice !=0 ? price.MinPrice : myData.CustomerPrice ?? 0,
        //                             PurchaseOrderQuantity = (int)Math.Ceiling(((percent.P1Quantity + percent.P2Quantity + percent.P3Quantity) / counting.DocDateCount * days) - ((balance.Balance) + onWay.NetQty ?? 0)),
        //                             NoVat = myData.NoVat.GetValueOrDefault(),
        //                             IsDeficient = myData.IsDeficient,
        //                             VatValue = 0 //CalculatedInView
        //                         });


        //        if (isDeficient)
        //        {
        //            var finalData2 =
        //                from item in _itemService.GetAll().AsQueryable().Where(x => x.IsDeficient && x.Locked == false)
        //                from section in _sectionService.GetAll().AsQueryable().Where(x => x.BaseId == item.SectionId).DefaultIfEmpty()
        //                from mainItem in _mainItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.MainItemId).DefaultIfEmpty()
        //                from subItem in _subItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.SubItemId).DefaultIfEmpty()
        //                from counting in myCount.AsQueryable().Where(x => x.ItemId == item.BaseId).DefaultIfEmpty()
        //                from balance in itemBalance.AsQueryable().Where(x => x.ItemId == item.BaseId).DefaultIfEmpty()
        //                from percent in itemPercent.AsQueryable().Where(x => x.ItemId == item.BaseId).DefaultIfEmpty()
        //                from onWay in OnWayQty.AsQueryable().Where(x => x.ItemId == item.BaseId).DefaultIfEmpty()
        //                from price in priceData.AsQueryable().Where(x => x.ItemId == item.BaseId).DefaultIfEmpty()
        //                select new ReplenishmentDataVm
        //                {
        //                    ItemId = item.BaseId,
        //                    PackageId = item.BuyMainPackageId,
        //                    ItemName = item.NameArab,
        //                    BalanceQuantity = balance != null ? balance.Balance != 0 ? balance.Balance : 0 : 0,
        //                    ActualAverage = counting != null ? counting.DocDateCount != 0 ? ((percent.P1Quantity != 0 ? percent.P1Quantity : 0) + (percent.P2Quantity != 0 ? percent.P2Quantity : 0) + (percent.P3Quantity != 0 ? percent.P3Quantity : 0)) / counting.DocDateCount : 0 : 0,
        //                    SectionName = section.SectionName,
        //                    MainItemName = mainItem.MainItemName,
        //                    SubItemName = subItem.SubItemName,
        //                    SupplierId = price != null ? price.SupplierId : 1,
        //                    NotReceivedQuantity = onWay != null ? onWay.NetQty ?? 0 : 0,
        //                    Price = (price != null ? (price.MinPrice != 0 ? price.MinPrice : item.CustomerPrice.GetValueOrDefault()) : item.CustomerPrice.GetValueOrDefault()) == 0 ? item.CustomerPrice.GetValueOrDefault() : price.MinPrice,
        //                    PurchaseOrderQuantity = percent != null && counting != null && balance != null && onWay != null ? counting.DocDateCount != 0 ? (int)Math.Ceiling((((percent.P1Quantity != 0 ? percent.P1Quantity : 0) + (percent.P2Quantity != 0 ? percent.P2Quantity : 0) + (percent.P3Quantity != 0 ? percent.P3Quantity : 0)) / counting.DocDateCount * days) - ((balance.Balance != 0 ? balance.Balance : 0) + onWay.NetQty ?? 0)) : 0 : 0,
        //                    NoVat = item.NoVat ?? false,
        //                    IsDeficient = item.IsDeficient,
        //                    VatValue = 0 //CalculatedInView
        //                };
        //            return finalData.Where(x => x.PurchaseOrderQuantity > 0).ToList().Union(finalData2.ToList()).Distinct(x => x.ItemId).ToList();
        //        }
        //        else
        //        {
        //            return finalData.Where(x => x.PurchaseOrderQuantity > 0).ToList();
        //        }

        // }
    }
}
