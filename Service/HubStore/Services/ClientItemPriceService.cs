using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Contracts;
using CoreOne;
using System.Linq;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class ClientItemPriceService : BaseService<ClientItemPrice>, IClientItemService
    {

        private readonly IItemService _itemService;
        private readonly ISubItemService _subItemService;
        private readonly IMainItemService _mainItemService;
        private readonly ISectionService _sectionService;
        private readonly IClientService _clientService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;


        public ClientItemPriceService(IRepository<ClientItemPrice> repository, IItemService itemService,
            ISubItemService subItemService, IMainItemService mainItemService, ISectionService sectionService,
            IClientService clientService, IItemCurrentBalanceService itemCurrentBalanceService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IStockInHeaderService stockInHeaderService, IStockInDetailService stockInDetailService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService, IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService) : base(repository)
        {

            // _clientItemService = clientItemService;
            _repository = repository;
            _itemService = itemService;
            _subItemService = subItemService;
            _mainItemService = mainItemService;
            _sectionService = sectionService;
            _clientService = clientService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailService = purchaseOrderDetailsService;

        }

        public IQueryable<ClientItemPriceVm> GetClientItemPrices()
        {


            var mainItems = _repository.GetAll().AsQueryable().Select(x => new ClientItemPriceVm()
            {
                BaseId = x.BaseId,
                ClientId = x.ClientId,
                ClientName = x.Client.NameArab,
                MainDiscount = x.MainDiscount,
                PriceDate = x.PriceDate,
                Remarks = x.Remarks,
                ImportTypeName = x.ImportType.NameArab,
                ItemTypeName = x.ItemType.NameArab,
                ItemId = x.ItemId,

                ItemName = x.ItemTypeId == 1 ? _sectionService.GetAll().AsQueryable().Where(y => y.BaseId == x.ItemId).Select(c => c.SectionName).FirstOrDefault()
                : x.ItemTypeId == 2 ? _mainItemService.GetAll().AsQueryable().Where(y => y.BaseId == x.ItemId).Select(c => c.MainItemName).FirstOrDefault()
                : x.ItemTypeId == 3 ? _subItemService.GetAll().AsQueryable().Where(y => y.BaseId == x.ItemId).Select(c => c.SubItemName).FirstOrDefault()
                : _itemService.GetAll().AsQueryable().Where(y => y.BaseId == x.ItemId).Select(c => c.NameArab).FirstOrDefault()
                //ItemName= _itemService.GetAll().AsQueryable().Where(x => x.BaseId == x.BaseId).Select(x => x.NameArab).FirstOrDefault()

            });
            return mainItems;
        }
        public IQueryable<ItemSellOrderVm> GetClientItemForSellOrder(int clientId, DateTime SoDocDate, int BranchId)
        {

            //   var client = _clientService.GetAll().AsQueryable().Where(c => c.BaseId == clientId).AsEnumerable()
            //var data = from item in _itemService.GetAll().AsQueryable()
            //from client in _clientService.GetAll().AsQueryable().Where(c => c.BaseId == clientId)
            //           from cItem in _repository.GetAll().AsQueryable().Where(ci => ci.ItemId == item.BaseId && ci.ClientId == clientId && ci.ItemTypeId == 4 && ci.PriceDate ==
            //                                                                        _repository.GetAll().AsQueryable()
            //                                                                            .Where(x => x.ItemId == ci.ItemId)
            //                                                                            .Max(y => y.PriceDate)).DefaultIfEmpty()
            //           from itemBalance in (from ib in _itemCurrentBalanceService.GetAll().AsQueryable().Where(itemBal => itemBal.ItemId == item.BaseId)
            //               group new { ib } by new { ib.ItemId }
            //               into g
            //               select new { itemId = g.Key.ItemId, balance = g.Sum(ibb => ibb.ib.BalanceQuantity) }).DefaultIfEmpty()
            //           select new ItemSellOrderVm()
            //           {
            //               ItemId = item.BaseId,
            //               ItemName = item.NameArab,
            //               SectionName = item.Section.SectionName,
            //               MainItemName = item.MainItem.MainItemName,
            //               SubItemName = item.SubItem.SubItemName,
            //               UnitPrice = item.CustomerPrice,
            //               VendorName = item.Vendor.NameArab,
            //               ActiveIngredientName = item.ActiveIngredient.ActiveIngredientName,
            //               BuyMainPackageId = item.BuyMainPackage.BaseId,
            //               BuyMainPackageName = item.BuyMainPackage.NameArab,
            //               BuySubPackageName = item.BuySubPackage.NameArab,
            //               BuyTradeTypeName = item.BuyTradeType.NameArab,
            //               MedicineFormName = item.MedicineForm.NameArab,
            //               ScientificGroupName = item.ScientificGroup.NameArab,
            //               SellMainPackageName = item.SellMainPackage.NameArab,
            //               SellSubPackageName = item.SellSubPackage.NameArab,
            //               SellTradeTypeName = item.SellTradeType.NameArab,
            //               Quantity = 0,
            //               AddedDiscount = 0,
            //               AddedDiscountValue = 0,
            //               MainDiscount = (cItem == null
            //                   ? ((item.ImportTypeId ?? 1) == 1
            //                       ? client.DiscountPercentNational ?? 0
            //                       : client.DiscountPercentExported ?? 0)
            //                   : cItem.MainDiscount ?? 0),
            //               PriceDate = (cItem != null ? cItem.PriceDate : DateTime.MinValue),
            //               MainDiscountValue = 0,
            //               ItemValue = 0,
            //               ValueAfterDeduction = 0,
            //               ValueAfterTaxes = 0,
            //               TaxesValue = 0,
            //               BonusQuantity = 0,
            //               StockAccount = (itemBalance == null ? 0 : itemBalance.balance )
            //           };


            if (BranchId <= 0)
            {
                return new List<ItemSellOrderVm>().AsQueryable();
            }
            else
            {
                var data = from itemClient in (
                        (from item in _itemService.GetAll().AsQueryable()
                         from client in ((from client in _clientService.GetAll().AsQueryable()
                                          where client.BaseId == clientId
                                          select new
                                          {
                                              client.DealerId,
                                              client.DiscountPercentExported,
                                              client.DiscountPercentNational,
                                              client.DistrictId,
                                              client.Email,
                                              client.EmployeeId,
                                              client.Fax,
                                              client.MaxDepositValue,
                                              client.MaxDiscountValue,
                                              client.PaidPercent,
                                              client.Phone,
                                              client.SalesPerson,
                                              client.Suspended,
                                              client.VatIncluded
                                          }))
                         select new { item, client }
                         )
                           )
                           join clientItemPrice in (
                                   (from clientItem in _repository.GetAll().AsQueryable()
                                    where
                                 (clientItem.ClientId == clientId && clientItem.ItemTypeId == 4) &&
                                 (clientItem.PriceDate == (from clientItemPrice in _repository.GetAll().AsQueryable()
                                                           where clientItemPrice.ItemId == clientItem.ItemId
                                                           select new
                                                           { clientItemPrice.PriceDate }).Max(p => p.PriceDate))
                                    select new
                                    {
                                        clientItem.BaseId,
                                        clientItem.ActionDate,
                                        clientItem.ActionType,
                                        clientItem.ClientId,
                                        clientItem.DocHeaderId,
                                        clientItem.Hide,
                                        clientItem.ImportTypeId,
                                        clientItem.ItemId,
                                        clientItem.ItemTypeId,
                                        clientItem.MainDiscount,
                                        clientItem.Notes,
                                        clientItem.PriceDate,
                                        clientItem.Remarks,
                                        clientItem.UserDesc
                                    })) on new { BaseId = itemClient.item.BaseId } equals new { BaseId = clientItemPrice.ItemId }
                               into clientItemPriceList
                           from clientItemPrice in clientItemPriceList.DefaultIfEmpty()
                           join itemCurrentBalance in (
                                   (from currentBalance in _itemCurrentBalanceService.GetAll().AsQueryable().Where(x => x.BranchId == BranchId)
                                    group currentBalance by new { currentBalance.ItemId } into g
                                    select new
                                    {
                                        g.Key.ItemId,
                                        balance = (int?)g.Sum(p => p.BalanceQuantity)
                                    })) on new { BaseId = itemClient.item.BaseId } equals new { BaseId = itemCurrentBalance.ItemId } into
                               itemCurrentBalanceList
                           from itemCurrentBalance in itemCurrentBalanceList.DefaultIfEmpty()
                           select new ItemSellOrderVm()
                           {
                               Locked = itemClient.item.Locked,
                               ItemId = itemClient.item.BaseId,
                               ItemName = itemClient.item.NameArab,
                               ItemNameEng = itemClient.item.NameEng,
                               SectionName = itemClient.item.Section.SectionName,
                               MainItemName = itemClient.item.MainItem.MainItemName,
                               SubItemName = itemClient.item.SubItem.SubItemName,
                               ConsumerPrice = itemClient.item.CustomerPrice.GetValueOrDefault(),
                               VendorName = itemClient.item.Vendor.NameArab,
                               //  ActiveIngredientName = itemClient.item.ActiveIngredient.ActiveIngredientName,
                               BuyMainPackageId = itemClient.item.BuyMainPackage.BaseId,
                               BuyMainPackageName = itemClient.item.BuyMainPackage.NameArab,
                               BuySubPackageName = itemClient.item.BuySubPackage.NameArab,
                               BuyTradeTypeName = itemClient.item.BuyTradeType.NameArab,
                               MedicineFormName = itemClient.item.MedicineForm.NameArab,
                               ScientificGroupName = itemClient.item.ScientificGroup.NameArab,
                               SellMainPackageName = itemClient.item.SellMainPackage.NameArab,
                               SellSubPackageName = itemClient.item.SellSubPackage.NameArab,
                               SellTradeTypeName = itemClient.item.SellTradeType.NameArab,
                               Quantity = 0,
                               AddedDiscount = 0,
                               AddedDiscountValue = clientItemPrice.BaseId,
                               MainDiscount = (Int64)((int?)itemClient.item.ImportTypeId ?? (int?)1) == 1
                                   ? (System.Decimal)((decimal?)itemClient.client.DiscountPercentNational ?? (decimal?)0.0)
                                   : (System.Decimal)((decimal?)itemClient.client.DiscountPercentExported ?? (decimal?)0.0),
                               PriceDate = clientItemPrice.PriceDate,
                               MainDiscountValue = 0,
                               ItemValue = 0,
                               ValueAfterDeduction = 0,
                               ValueAfterTaxes = 0,
                               TaxesValue = 0,
                               BonusQuantity = 0,
                               StockAccount = itemCurrentBalance.balance,
                               IsDeficient = itemClient.item.IsDeficient,
                               QuotaQuantity = itemClient.item.QuotaQuantity,
                               IsAdmin = false,
                               NoVat = itemClient.item.NoVat,
                               IsPromoted = itemClient.item.IsPromoted,
                               OfferStartDate = itemClient.item.OfferStartDate,
                               OfferEndDate = itemClient.item.OfferEndDate,
                               OfferEndedDate = itemClient.item.OfferEndedDate,
                               PackageCount = itemClient.item.PackageCount
                           };



                //       var OnWayQty =
                //           from PurchaseData in (
                //(from PurchaseOrderDetails in _purchaseOrderDetailService.GetAll().AsQueryable()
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
                //               (from stockindetails in _stockInDetailService.GetAll().AsQueryable()
                //                join stockinheaders in _stockInHeaderService.GetAll().AsQueryable() on new { StockInId = stockindetails.StockInId } equals new { StockInId = stockinheaders.BaseId }
                //                group new { stockinheaders, stockindetails } by new
                //                {
                //                    stockinheaders.PurchaseOrderId,
                //                    stockindetails.ItemId
                //                } into g
                //                select new
                //                {
                //                    g.Key.PurchaseOrderId,
                //                    g.Key.ItemId,
                //                    ToTStockIn = (int?)g.Sum(p => p.stockindetails.QuantityReceived)
                //                }))
                //                 on new { PurchaseData.PurshID, PurchaseData.ItemId }
                //             equals new { PurshID = StocInData.PurchaseOrderId.GetValueOrDefault(), StocInData.ItemId } into StocInData_join
                //           from StocInData in StocInData_join.DefaultIfEmpty()
                //           join PoReturne in (
                //               (from PurchaseOrderReturnDetails in _purchaseOrderReturnDetailService.GetAll().AsQueryable()
                //                join PurchaseOrderReturnHeaders in _purchaseOrderReturnHeaderService.GetAll().AsQueryable() on new { PoReturnId = PurchaseOrderReturnDetails.PoReturnId } equals new { PoReturnId = PurchaseOrderReturnHeaders.BaseId }
                //                group new { PurchaseOrderReturnHeaders, PurchaseOrderReturnDetails } by new
                //                {
                //                    PurchaseOrderReturnHeaders.PurchaseOrderId,
                //                    PurchaseOrderReturnDetails.ItemId
                //                } into g
                //                select new
                //                {
                //                    g.Key.PurchaseOrderId,
                //                    g.Key.ItemId,
                //                    ToTPoReturneQty = (int?)g.Sum(p => p.PurchaseOrderReturnDetails.Quantity)
                //                }))
                //                 on new { PurchaseData.PurshID, PurchaseData.ItemId }
                //             equals new { PurshID = PoReturne.PurchaseOrderId, PoReturne.ItemId } into PoReturne_join
                //           from PoReturne in PoReturne_join.DefaultIfEmpty()
                //           group new { PurchaseData, StocInData, PoReturne } by new
                //           {
                //               PurchaseData.ItemId
                //           } into g
                //           select new
                //           {
                //               g.Key.ItemId,
                //               NetQty = (g.Sum(p => ((Decimal?)p.PurchaseData.ToTBuyQty ??
                //               (Decimal?)0)) - (g.Sum(p => ((Int32?)p.StocInData.ToTStockIn ??
                //               (Int32?)0)) + g.Sum(p => ((Int32?)p.PoReturne.ToTPoReturneQty ?? (Int32?)0))))
                //           };
                ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                ///


                //if (data != null)
                //{
                //    foreach (var item in data)
                //    {

                //        //Get the PurchaseOrder Qty of specific item not Closed of specific supplier
                //        var purchaseOrder = (from poHeader in _purchaseOrderHeaderService.GetAll().AsEnumerable().Where(x => x.Closed == false)
                //                             join poDetail in _purchaseOrderDetailService.GetAll().AsEnumerable().Where(x => x.ItemId == item.ItemId) on poHeader.BaseId equals poDetail.PurchaseOrderId into podata
                //                             select podata).FirstOrDefault();

                //        if (purchaseOrder != null)
                //        {
                //            var poQty = purchaseOrder.Sum(x => x.Quantity);

                //            //Get the StockIn Qty of specific item not Closed of specific supplier
                //            var stockIn = (from poData in purchaseOrder
                //                           join stockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.SupplierId == item.SupplierId) on poData.PurchaseOrderId equals stockInHeader.PurchaseOrderId into stockInPo
                //                           from Joindata in stockInPo.DefaultIfEmpty()
                //                           join stockInDetail in _stockInDetailService.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId) on Joindata.BaseId equals stockInDetail.StockInId into stockinDetailPo
                //                           from JoinDetailData in stockinDetailPo.DefaultIfEmpty()
                //                           select JoinDetailData.QuantityReceived).FirstOrDefault();

                //            //Get the poReturn Qty of specific item not Closed of specific supplier
                //            var PoReturn = (from poData in purchaseOrder join poReturn in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.SupplierId == item.SupplierId) on poData.PurchaseOrderId equals poReturn.SupplierId into JoinData from JoinPoReturnH in JoinData.DefaultIfEmpty() join poReturnDetail in _purchaseOrderDetailService.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId) on JoinPoReturnH.BaseId equals poReturnDetail.PurchaseOrderId into PoReturnDetailData from JoinPoReturn in PoReturnDetailData.DefaultIfEmpty() select JoinPoReturn.Quantity).FirstOrDefault();




                //            // Making Calculations on PurchaseOrder,StockIn, and poReturn
                //            var TotalOnWayQty = poQty + stockIn + PoReturn;
                //            item.QuantityOnWay = TotalOnWayQty.GetValueOrDefault();
                //        }
                //    }
                //}
                 var FinalData = (from D1 in data
                                    //join D2 in OnWayQty on D1.ItemId equals D2.ItemId into SubmittedData
                                    //from FD in SubmittedData.DefaultIfEmpty()
                                select new ItemSellOrderVm()
                                {
                                    ItemId = D1.ItemId,
                                    ItemName = D1.ItemName,
                                    ItemNameEng = D1.ItemNameEng,
                                    SectionName = D1.SectionName,
                                    MainItemName = D1.MainItemName,
                                    SubItemName = D1.SubItemName,
                                    ConsumerPrice = D1.ConsumerPrice,
                                    VendorName = D1.VendorName,
                                    ActiveIngredientName = D1.ActiveIngredientName,
                                    BuyMainPackageId = D1.BuyMainPackageId,
                                    BuyMainPackageName = D1.BuyMainPackageName,
                                    BuySubPackageName = D1.BuySubPackageName,
                                    BuyTradeTypeName = D1.BuyTradeTypeName,
                                    MedicineFormName = D1.MedicineFormName,
                                    ScientificGroupName = D1.ScientificGroupName,
                                    SellMainPackageName = D1.SellMainPackageName,
                                    SellSubPackageName = D1.SellSubPackageName,
                                    SellTradeTypeName = D1.SellTradeTypeName,
                                    Quantity = 0,
                                    AddedDiscount = 0,
                                    AddedDiscountValue = D1.AddedDiscountValue,
                                    MainDiscount = D1.MainDiscount,
                                    PriceDate = D1.PriceDate,
                                    MainDiscountValue = 0,
                                    ItemValue = 0,
                                    ValueAfterDeduction = 0,
                                    ValueAfterTaxes = 0,
                                    TaxesValue = 0,
                                    BonusQuantity = 0,
                                    StockAccount = D1.StockAccount,
                                    IsDeficient = D1.IsDeficient,
                                    QuotaQuantity = D1.QuotaQuantity,
                                    IsAdmin = false,
                                    NoVat = D1.NoVat,
                                    //  QuantityOnWay = FD.NetQty.GetValueOrDefault(),
                                    IsPromoted = D1.IsPromoted,
                                    OfferStartDate = D1.OfferStartDate,
                                    OfferEndDate = D1.OfferEndDate,
                                    OfferEndedDate = D1.OfferEndedDate,
                                    Locked = D1.Locked,
                                    PackageCount = D1.PackageCount
                                }).AsQueryable();


                //FinalData = FinalData.Where(x => (x.IsPromoted == false) || (x.IsPromoted == true && x.OfferStartDate <= SoDocDate && x.OfferEndDate >= SoDocDate));
                return FinalData;

            }


            //var data = from item in _itemService.GetAll().AsQueryable()
            //from client in _clientService.GetAll().AsQueryable().Where(c => c.BaseId == clientId).DefaultIfEmpty()
            //from cItem in _repository.GetAll().AsQueryable().Where(ci => ci.ItemId == item.BaseId && ci.PriceDate ==
            //                                                                        _repository.GetAll().AsQueryable()
            //                                                                            .Where(x => x.ItemId == ci.ItemId)
            //                                                                            .Max(y => y.PriceDate)).DefaultIfEmpty()
            //from itemBalance in _itemCurrentBalanceService.GetAll().AsQueryable().Where(ib => ib.ItemId == item.BaseId).DefaultIfEmpty()
            //group new { item, client, cItem, itemBalance} by new
            //{
            //    itemId = item.BaseId,
            //    itemName = item.NameArab,
            //    section = item.Section.SectionName,
            //    mainItem = item.MainItem.MainItemName,
            //    subItem = item.SubItem.SubItemName,
            //    customerPrice= item.CustomerPrice,
            //    vendor = item.Vendor.NameArab,
            //    activeIngredient = item.ActiveIngredient.ActiveIngredientName,
            //    buyMainPackageId=item.BuyMainPackageId,
            //    buyMainPackageName = item.BuyMainPackage.NameArab,
            //    buySubPackageId = item.BuySubPackageId,
            //    buySubPackageName = item.BuySubPackage.NameArab,
            //    buyTradeType = item.BuyTradeType.NameArab,
            //    medicineForm = item.MedicineForm.NameArab,
            //    scientificGroup = item.ScientificGroup.NameArab,
            //    sellMainPackage = item.SellMainPackage.NameArab,
            //    sellSubPackage = item.SellSubPackage.NameArab,
            //    sellTradeType = item.SellTradeType.NameArab,
            //    importType = item.ImportType.NameArab,
            //    stockAccount = item.StockAccount,
            //    mainDiscount = (cItem == null
            //        ? (item.ImportTypeId.GetValueOrDefault(1) == 1
            //            ? client.DiscountPercentNational
            //            : client.DiscountPercentExported)
            //        : cItem.MainDiscount),
            //    priceDate = (cItem != null ? cItem.PriceDate : DateTime.MinValue)
            //} into g
            //select new ItemSellOrderVm()
            //{
            //               ItemId = g.Key.itemId,
            //               ItemName = g.Key.itemName,
            //               SectionName = g.Key.section,
            //               MainItemName = g.Key.mainItem,
            //               SubItemName = g.Key.subItem,
            //               UnitPrice = g.Key.customerPrice,
            //               VendorName = g.Key.vendor,
            //               ActiveIngredientName = g.Key.activeIngredient,
            //               BuyMainPackageId = g.Key.buyMainPackageId,
            //               BuyMainPackageName = g.Key.buyMainPackageName,
            //               BuySubPackageName = g.Key.buySubPackageName,
            //               BuyTradeTypeName = g.Key.buyTradeType,
            //               MedicineFormName = g.Key.medicineForm,
            //               ScientificGroupName = g.Key.scientificGroup,
            //               SellMainPackageName = g.Key.sellMainPackage,
            //               SellSubPackageName = g.Key.sellSubPackage,
            //               SellTradeTypeName = g.Key.buyTradeType,
            //               Quantity = 0,
            //               AddedDiscount = 0,
            //               AddedDiscountValue = 0,
            //               MainDiscount = g.Key.mainDiscount,
            //               PriceDate = g.Key.priceDate,
            //               MainDiscountValue = 0,
            //               ItemValue = 0,
            //               ValueAfterDeduction = 0,
            //               ValueAfterTaxes = 0,
            //               TaxesValue = 0,
            //               BonusQuantity = 0,
            //               StockAccount = g.Sum(gg=> gg.itemBalance.BalanceQuantity)
            //           };



            //       var ClientItem = _repository.GetAll().AsQueryable().Where(c => c.ClientId == clientId);
            //var items = _itemService.GetAll().AsQueryable().Where(x => x.SectionId != 6).Select(item => new ItemSellOrderVm()
            //{
            //    ItemId = item.BaseId,
            //    ItemName = item.NameArab,
            //    SectionName = item.Section.SectionName,
            //    MainItemName = item.MainItem.MainItemName,
            //    SubItemName = item.SubItem.SubItemName,
            //    UnitPrice = item.CustomerPrice,
            //    VendorName = item.Vendor.NameArab,
            //    ActiveIngredientName = item.ActiveIngredient.ActiveIngredientName,
            //    BuyMainPackageId = item.BuyMainPackage.BaseId,
            //    BuyMainPackageName = item.BuyMainPackage.NameArab,
            //    BuySubPackageName = item.BuySubPackage.NameArab,
            //    BuyTradeTypeName = item.BuyTradeType.NameArab,
            //    MedicineFormName = item.MedicineForm.NameArab,
            //    ScientificGroupName = item.ScientificGroup.NameArab,
            //    SellMainPackageName = item.SellMainPackage.NameArab,
            //    SellSubPackageName = item.SellSubPackage.NameArab,
            //    SellTradeTypeName = item.SellTradeType.NameArab,
            //    Quantity = 0,
            //    AddedDiscount = 0,
            //    AddedDiscountValue = 0,
            //    MainDiscount = ClientItem.Where(x => x.ItemId == item.BaseId).OrderByDescending(x => x.BaseId).Take(1).Select(x => x.MainDiscount).FirstOrDefault(),
            //    PriceDate = ClientItem.Where(x => x.ItemId == item.BaseId).OrderByDescending(x => x.BaseId).Take(1).Select(x => x.PriceDate).FirstOrDefault(),
            //    MainDiscountValue = 0,
            //    ItemValue = 0,
            //    ValueAfterDeduction = 0,
            //    ValueAfterTaxes = 0,
            //    TaxesValue = 0,
            //    BonusQuantity = 0,
            //    StockAccount = item.StockAccount
            //}).OrderByDescending(x => x.StockAccount);





        }
        public List<ClientSectionVm> GetClientItemPriceSections(int DiscountValue, int ClientId)
        {

            var ClientSections = _repository.GetAll().AsQueryable().Where(x => x.ClientId == ClientId && x.ItemTypeId == 1).Select(s => new { ItemId = s.ItemId }).ToList();

            var Sections = _sectionService.GetAll().ToList().Where(x => !ClientSections.Any(a => a.ItemId == x.BaseId)).Select(c => new ClientSectionVm
            {
                BaseId = c.BaseId,
                Discount = DiscountValue,
                SectionDescription = c.SectionDescription,
                SectionName = c.SectionName,
                Notes = c.Notes
            }).ToList();


            //var Final = from sections in _sectionService.GetAll().ToList()
            //            where
            //              !
            //                (from Sections0 in _sectionService.GetAll().ToList()
            //                 where
            //         (from ClientItemPrices in _repository.GetAll().ToList()
            //          where
            //            ClientItemPrices.ItemTypeId == 1 &&
            //            ClientItemPrices.ClientId == ClientId
            //          select new
            //          {
            //              ClientItemPrices.ItemId
            //          }).Contains(new { ItemId = Sections0.BaseId })
            //                 select new
            //                 {
            //                     Sections0.BaseId
            //                 }).Contains(new { BaseId = sections.BaseId })
            //            select new ClientSectionVm
            //            {
            //                BaseId = sections.BaseId,
            //                SectionName = sections.SectionName,
            //                SectionDescription = sections.SectionDescription,
            //                Discount= DiscountValue,
            //                ChildSectionName = sections.ChildSectionName,
            //                Notes = sections.Notes,

            //            };

            return Sections.ToList();
        }
        public List<ClientMainItemsVm> GetGenericClientMainItems(int DiscountValue, int ClientId)
        {
            var ClientMainItems = _repository.GetAll().AsQueryable().Where(x => x.ClientId == ClientId && x.ItemTypeId == 2).Select(s => new { ItemId = s.ItemId }).ToList();
            var mainItems = _mainItemService.GetMainItems().Where(x => !ClientMainItems.Any(a => a.ItemId == x.BaseId)).Select(x => new ClientMainItemsVm()
            {
                BaseId = x.BaseId,
                MainItemName = x.MainItemName,
                Discount = DiscountValue,
                MainItemDescription = x.MainItemDescription,
                Notes = x.Notes,

            });
            return mainItems.ToList();

            //var Final = from MainItems in _mainItemService.GetAll().AsQueryable().ToList()
            //            where
            //              !
            //                (from MainItems0 in _mainItemService.GetAll().AsQueryable().ToList()
            //                 where
            //         (from ClientItemPrices in _repository.GetAll().AsQueryable().ToList()
            //          where
            //            ClientItemPrices.ItemTypeId == 2 &&
            //            ClientItemPrices.ClientId == ClientId
            //          select new
            //          {
            //              ClientItemPrices.ItemId
            //          }).Contains(new { ItemId = MainItems0.BaseId })
            //                 select new
            //                 {
            //                     MainItems0.BaseId
            //                 }).Contains(new { BaseId = MainItems.BaseId })
            //            select new ClientMainItemsVm
            //            {
            //                BaseId = MainItems.BaseId,
            //                MainItemName = MainItems.MainItemName,
            //                MainItemDescription = MainItems.MainItemDescription,
            //                ChildMainItemName = MainItems.ChildMainItemName,
            //                Notes = MainItems.Notes,
            //                Discount = DiscountValue

            //            };

            //return Final.AsQueryable();

        }
        public List<ClientSubItemsVm> GetGenricSubItems(int DiscountValue, int ClientId)
        {
            var ClientSubItems = _repository.GetAll().AsQueryable().Where(x => x.ClientId == ClientId && x.ItemTypeId == 3).Select(s => new { ItemId = s.ItemId }).ToList();
            var mainItems = _subItemService.GetSubItems().Where(x => !ClientSubItems.Any(a => a.ItemId == x.BaseId)).Select(x => new ClientSubItemsVm()
            {
                BaseId = x.BaseId,
                SubItemName = x.SubItemName,
                Discount = DiscountValue,
                SubItemDescription = x.SubItemDescription,
                Notes = x.Notes,

            });
            return mainItems.ToList();


            //var Final = from SubItems in _subItemService.GetAll().ToList()
            //            where
            //              !
            //                (from SubItems0 in _subItemService.GetAll().ToList()
            //                 where
            //         (from ClientItemPrices in _repository.GetAll().ToList()
            //          where
            //            ClientItemPrices.ItemTypeId == 3 &&
            //            ClientItemPrices.ClientId == ClientId
            //          select new
            //          {
            //              ClientItemPrices.ItemId
            //          }).Contains(new { ItemId = SubItems0.BaseId })
            //                 select new
            //                 {
            //                     SubItems0.BaseId
            //                 }).Contains(new { BaseId = SubItems.BaseId })
            //            select new ClientSubItemsVm
            //            {
            //                BaseId = SubItems.BaseId,
            //                SubItemName = SubItems.ChildSubItemName,
            //                SubItemDescription = SubItems.ChildSubItemName,
            //                ChildSubItemName = SubItems.ChildSubItemName,
            //                Notes = SubItems.Notes,
            //                Discount=DiscountValue

            //            };

            //return Final.ToList();
        }
        public IQueryable<ClientItemsPriceVm> GenericGetAllItems(int DiscountValue, int ClientId)
        {
            var clientItems = _repository.GetAll().AsQueryable().Where(ss => ss.ClientId == ClientId);
            //&&
            //                                                                         (ss.StartDate <= PriceDate && (ss.EndDate >= PriceDate || ss.EndDate == null))) ;

            var Final = (from item in _itemService.GetAll().AsQueryable()
                         from client in clientItems.Where(s => s.ItemId == item.BaseId).DefaultIfEmpty()
                         where client == null
                         select new ClientItemsPriceVm()
                         {
                             BaseId = item.BaseId,
                             NameArab = item.NameArab,
                             ImportTypeId = (int)item.ImportTypeId,
                             Discount = DiscountValue,
                             Notes = item.Notes,
                             ActiveIngredientConcentrate = item.ActiveIngredientConcentrate,
                             AskQuantity = item.AskQuantity,
                             BasicPrice = item.BasicPrice,
                             BuySubPackageCount = item.BuySubPackageCount,
                             Caution = item.Caution,
                             CostWithoutVat = item.CostWithoutVat,
                             CoverageDays = item.CoverageDays,
                             CustomerPrice = item.CustomerPrice,
                             ExternalBarCode = item.ExternalBarCode,
                             InternalBarCode = item.InternalBarCode,
                             MaxQuantity = item.MaxQuantity,
                             MinQuantity = item.MinQuantity,
                             NameEng = item.NameEng,
                             ProfitAmount = item.ProfitAmount,
                             UnitPrice = item.UnitPrice
                         });



            //var Final = from Items in _itemService.GetAll().AsQueryable()
            //            where
            //              !
            //                (from Items0 in _itemService.GetAllItems()
            //                 where
            //         (from ClientItemPrices in _repository.GetAll()
            //          where
            //            ClientItemPrices.ItemTypeId == 4 &&
            //            ClientItemPrices.ClientId == ClientId
            //          select new
            //          {
            //              ClientItemPrices.ItemId
            //          }).Contains(new { ItemId = Items0.BaseId })
            //                 select new
            //                 {
            //                     Items0.BaseId
            //                 }).Contains(new { BaseId = Items.BaseId })
            //            select new ClientItemsPriceVm
            //            {
            //                BaseId = Items.BaseId,
            //                NameArab = Items.NameArab,
            //                ImportTypeId = (int)Items.ImportTypeId,
            //                Discount = DiscountValue,
            //                Notes = Items.Notes,
            //                ActiveIngredientConcentrate = Items.ActiveIngredientConcentrate,
            //                AskQuantity = Items.AskQuantity,
            //                BasicPrice = Items.BasicPrice,
            //                BuySubPackageCount = Items.BuySubPackageCount,
            //                Caution = Items.Caution,
            //                CostWithoutVat = Items.CostWithoutVat,
            //                CoverageDays = Items.CoverageDays,
            //                CustomerPrice = Items.CustomerPrice,
            //                ExternalBarCode = Items.ExternalBarCode,
            //                InternalBarCode = Items.InternalBarCode,
            //                MaxQuantity = Items.MaxQuantity,
            //                MinQuantity = Items.MinQuantity,
            //                NameEng = Items.NameEng,
            //                ProfitAmount = Items.ProfitAmount,
            //                UnitPrice = Items.UnitPrice

            //            };


            // List<ClientItemsPriceVm> FinalList = new List<ClientItemsPriceVm>(Final);


            return Final;
        }

        public IQueryable<ItemSellOrderVm> GetClientItemForSellOrderAutoComplete(int clientId, DateTime SoDocDate, int BranchId, int itemId)
        {
            if (BranchId <= 0)
            {
                return new List<ItemSellOrderVm>().AsQueryable();
            }
            else
            {
                var data = from itemClient in (
                        (from item in _itemService.GetAll().AsQueryable().Where(n => n.BaseId == itemId)
                         from client in ((from client in _clientService.GetAll().AsQueryable()
                                          where client.BaseId == clientId
                                          select new
                                          {
                                              client.DealerId,
                                              client.DiscountPercentExported,
                                              client.DiscountPercentNational,
                                              client.DistrictId,
                                              client.Email,
                                              client.EmployeeId,
                                              client.Fax,
                                              client.MaxDepositValue,
                                              client.MaxDiscountValue,
                                              client.PaidPercent,
                                              client.Phone,
                                              client.SalesPerson,
                                              client.Suspended,
                                              client.VatIncluded
                                          }))
                         select new { item, client }
                         )
                           )
                           join clientItemPrice in (
                                   (from clientItem in _repository.GetAll().AsQueryable()
                                    where
                                 (clientItem.ClientId == clientId && clientItem.ItemTypeId == 4) && clientItem.ItemId == itemId &&
                                 (clientItem.PriceDate == (from clientItemPrice in _repository.GetAll().AsQueryable()
                                                           where clientItemPrice.ItemId == clientItem.ItemId
                                                           select new
                                                           { clientItemPrice.PriceDate }).Max(p => p.PriceDate))
                                    select new
                                    {
                                        clientItem.BaseId,
                                        clientItem.ActionDate,
                                        clientItem.ActionType,
                                        clientItem.ClientId,
                                        clientItem.DocHeaderId,
                                        clientItem.Hide,
                                        clientItem.ImportTypeId,
                                        clientItem.ItemId,
                                        clientItem.ItemTypeId,
                                        clientItem.MainDiscount,
                                        clientItem.Notes,
                                        clientItem.PriceDate,
                                        clientItem.Remarks,
                                        clientItem.UserDesc
                                    })) on new { BaseId = itemClient.item.BaseId } equals new { BaseId = clientItemPrice.ItemId }
                               into clientItemPriceList
                           from clientItemPrice in clientItemPriceList.DefaultIfEmpty()
                           join itemCurrentBalance in (
                                   (from currentBalance in _itemCurrentBalanceService.GetAll().AsQueryable().Where(x => x.BranchId == BranchId)
                                    group currentBalance by new { currentBalance.ItemId } into g
                                    select new
                                    {
                                        g.Key.ItemId,
                                        balance = (int?)g.Sum(p => p.BalanceQuantity)
                                    })) on new { BaseId = itemClient.item.BaseId } equals new { BaseId = itemCurrentBalance.ItemId } into
                               itemCurrentBalanceList
                           from itemCurrentBalance in itemCurrentBalanceList.DefaultIfEmpty()
                           select new ItemSellOrderVm()
                           {
                               Locked = itemClient.item.Locked,
                               ItemId = itemClient.item.BaseId,
                               ItemName = itemClient.item.NameArab,
                               ItemNameEng = itemClient.item.NameEng,
                               SectionName = itemClient.item.Section.SectionName,
                               MainItemName = itemClient.item.MainItem.MainItemName,
                               SubItemName = itemClient.item.SubItem.SubItemName,
                               ConsumerPrice = itemClient.item.CustomerPrice.GetValueOrDefault(),
                               VendorName = itemClient.item.Vendor.NameArab,
                               //  ActiveIngredientName = itemClient.item.ActiveIngredient.ActiveIngredientName,
                               BuyMainPackageId = itemClient.item.BuyMainPackage.BaseId,
                               BuyMainPackageName = itemClient.item.BuyMainPackage.NameArab,
                               BuySubPackageName = itemClient.item.BuySubPackage.NameArab,
                               BuyTradeTypeName = itemClient.item.BuyTradeType.NameArab,
                               MedicineFormName = itemClient.item.MedicineForm.NameArab,
                               ScientificGroupName = itemClient.item.ScientificGroup.NameArab,
                               SellMainPackageName = itemClient.item.SellMainPackage.NameArab,
                               SellSubPackageName = itemClient.item.SellSubPackage.NameArab,
                               SellTradeTypeName = itemClient.item.SellTradeType.NameArab,
                               Quantity = 0,
                               AddedDiscount = 0,
                               AddedDiscountValue = clientItemPrice.BaseId,
                               MainDiscount = (Int64)((int?)itemClient.item.ImportTypeId ?? (int?)1) == 1
                                   ? (System.Decimal)((decimal?)itemClient.client.DiscountPercentNational ?? (decimal?)0.0)
                                   : (System.Decimal)((decimal?)itemClient.client.DiscountPercentExported ?? (decimal?)0.0),
                               PriceDate = clientItemPrice.PriceDate,
                               MainDiscountValue = 0,
                               ItemValue = 0,
                               ValueAfterDeduction = 0,
                               ValueAfterTaxes = 0,
                               TaxesValue = 0,
                               BonusQuantity = 0,
                               StockAccount = itemCurrentBalance.balance,
                               IsDeficient = itemClient.item.IsDeficient,
                               QuotaQuantity = itemClient.item.QuotaQuantity,
                               IsAdmin = false,
                               NoVat = itemClient.item.NoVat,
                               IsPromoted = itemClient.item.IsPromoted,
                               OfferStartDate = itemClient.item.OfferStartDate,
                               OfferEndDate = itemClient.item.OfferEndDate,
                               OfferEndedDate = itemClient.item.OfferEndedDate,
                               PackageCount = itemClient.item.PackageCount
                           };

                var FinalData = (from D1 in data
                                 select new ItemSellOrderVm()
                                 {
                                     ItemId = D1.ItemId,
                                     ItemName = D1.ItemName,
                                     ItemNameEng = D1.ItemNameEng,
                                     SectionName = D1.SectionName,
                                     MainItemName = D1.MainItemName,
                                     SubItemName = D1.SubItemName,
                                     ConsumerPrice = D1.ConsumerPrice,
                                     VendorName = D1.VendorName,
                                     ActiveIngredientName = D1.ActiveIngredientName,
                                     BuyMainPackageId = D1.BuyMainPackageId,
                                     BuyMainPackageName = D1.BuyMainPackageName,
                                     BuySubPackageName = D1.BuySubPackageName,
                                     BuyTradeTypeName = D1.BuyTradeTypeName,
                                     MedicineFormName = D1.MedicineFormName,
                                     ScientificGroupName = D1.ScientificGroupName,
                                     SellMainPackageName = D1.SellMainPackageName,
                                     SellSubPackageName = D1.SellSubPackageName,
                                     SellTradeTypeName = D1.SellTradeTypeName,
                                     Quantity = 0,
                                     AddedDiscount = 0,
                                     AddedDiscountValue = D1.AddedDiscountValue,
                                     MainDiscount = D1.MainDiscount,
                                     PriceDate = D1.PriceDate,
                                     MainDiscountValue = 0,
                                     ItemValue = 0,
                                     ValueAfterDeduction = 0,
                                     ValueAfterTaxes = 0,
                                     TaxesValue = 0,
                                     BonusQuantity = 0,
                                     StockAccount = D1.StockAccount,
                                     IsDeficient = D1.IsDeficient,
                                     QuotaQuantity = D1.QuotaQuantity,
                                     IsAdmin = false,
                                     NoVat = D1.NoVat,
                                     //  QuantityOnWay = FD.NetQty.GetValueOrDefault(),
                                     IsPromoted = D1.IsPromoted,
                                     OfferStartDate = D1.OfferStartDate,
                                     OfferEndDate = D1.OfferEndDate,
                                     OfferEndedDate = D1.OfferEndedDate,
                                     Locked = D1.Locked,
                                     PackageCount = D1.PackageCount
                                 }).AsQueryable();

                return FinalData;
            }
        }

        //public int GetBalanceForItem(int itemId, int itemPackageId ,int branchId , decimal price)
        //{
        //   return _itemCurrentBalanceService.GetBalanceForItem(itemId, itemPackageId, branchId);
        //}
    }
}
