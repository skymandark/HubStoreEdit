using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using Newtonsoft.Json;
using static Newtonsoft.Json.JsonConvert;
using CoreOne.HubStore.Contracts;
using System.Buffers.Text;

namespace Service.HubStore.Services
{
    public class ItemCurrentBalanceService : BaseService<ItemCurrentBalance>, IItemCurrentBalanceService
    {
        private readonly IItemService _itemService;
        private readonly IItemCostService _itemCostService;
        private readonly IRequestService _requestService;
        private readonly IPackageService _packageService;
        private readonly IBranchService _branchService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IVendorService _vendorService;
        private readonly ILogService _logService;
        private readonly IItemPackageService _itemPackageService;
        public ItemCurrentBalanceService(IRepository<ItemCurrentBalance> repository, IBranchService branchService, IPackageService packageService, IRequestService requestService, ISystemUtilityService systemUtilityService, IMainItemService mainItemService, ISectionService sectionService, ISubItemService subItemService, IItemService itemService, IItemCostService itemCostService, IVendorService vendorService, ILogService logService, IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _vendorService = vendorService;
            _logService = logService;
            _itemService = itemService;
            _itemCostService = itemCostService;
            _branchService = branchService;
            _packageService = packageService;
            _requestService = requestService;
            _systemUtilityService = systemUtilityService;
            _subItemService = subItemService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;

        }


        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public IQueryable<DeficiencyReportDto> DeficiencyCurrentBalance(int? MaxType, DateTime? FilterExpireDate, int branchId, int vendorId)
        //{

        //    if (MaxType == null && FilterExpireDate == null)
        //    {
        //        return new List<DeficiencyReportDto>().AsQueryable();
        //    }

        //    else if (branchId > 0)
        //    {
        //        var Data = FilterExpireDate != null ? DeficiencyDetailedCurrentBalance(branchId, vendorId) : DeficiencyGroupedCurrentBalance(branchId, vendorId);
        //        if (MaxType == 1)
        //        {
        //            Data = Data.Where(x => x.AskQuantity >= x.BalanceQuantity);
        //        };

        //        if (MaxType == 2)
        //        {
        //            Data = Data.Where(x => x.SafeQuantity >= x.BalanceQuantity);
        //        }

        //        if (FilterExpireDate != null)
        //        {
        //            Data = Data.Where(x => x.ExpireDate <= FilterExpireDate);
        //        }

        //        return Data;
        //    }

        //    else // على مستوى الشركة
        //    {
        //        var Data = DeficiencyOnComapnyStage(FilterExpireDate, vendorId);
        //        if (MaxType == 1)
        //        {
        //            Data = Data.Where(x => x.AskQuantity >= x.BalanceQuantity);
        //        };
        //        if (MaxType == 2)
        //        {
        //            Data = Data.Where(x => x.SafeQuantity >= x.BalanceQuantity);
        //        }
        //        if (FilterExpireDate != null)
        //        {
        //            Data = DeficiencyOnComapnyStage(FilterExpireDate, vendorId);
        //        }
        //        return Data;
        //    }
        //}

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public IQueryable<DeficiencyReportDto> DeficiencyDetailedCurrentBalance(int branchId, int vendorId)
        //{
        //    var Data = (from currentBalance in _repository.GetAll().AsQueryable()
        //                join item in _itemService.GetAll().AsQueryable() on currentBalance.ItemId equals item.BaseId
        //                join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
        //                join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
        //                join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
        //                join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
        //                join branch in _branchService.GetAll().AsQueryable() on currentBalance.BranchId equals branch.BaseId
        //                //join package in _packageService.GetAll().AsQueryable() on currentBalance.PackageId equals package.BaseId --------->> fuck area
        //                group new { item, currentBalance, mainItem, subItem, section, branch, /*package*/ } by new { itemId = item.BaseId, item.NameArab, item.NameEng, SectionId = section.BaseId, section.SectionName, subItemId = subItem.BaseId, subItem.SubItemName, MainItemId = mainItem.BaseId, mainItem.MainItemName, /*PackageId = package.BaseId, PackageName = package.NameArab,*/ BranchId = branch.BaseId, BranchName = branch.Name_Arab, item.SafeQuantity, item.AskQuantity, currentBalance.ExpireDate, VendorId = vendor.BaseId } into g
        //                where g.Key.BranchId == branchId
        //                select new DeficiencyReportDto
        //                {
        //                    AskQuantity = g.Key.AskQuantity,
        //                    BalanceQuantity = g.Sum(x => x.currentBalance.BalanceQuantity),
        //                    BranchId = g.Key.BranchId,
        //                    BranchName = g.Key.BranchName,
        //                    ItemId = g.Key.itemId,
        //                    ItemName = g.Key.NameArab,
        //                    ItemNameEng = g.Key.NameEng,
        //                    MainItemName = g.Key.MainItemName,
        //                    //PackageId = g.Key.PackageId,  --------->> fuck area
        //                    //PackageName = g.Key.PackageName, --------->> fuck area
        //                    SafeQuantity = g.Key.SafeQuantity,
        //                    SectionName = g.Key.SectionName,
        //                    SubItemName = g.Key.SubItemName,
        //                    ExpireDate = g.Key.ExpireDate,
        //                    VendorId = g.Key.VendorId
        //                }).AsQueryable();

        //    Data = vendorId > 0 ? Data.Where(x => x.VendorId == vendorId) : Data;
        //    return Data;

        //}

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public IQueryable<DeficiencyReportDto> DeficiencyGroupedCurrentBalance(int branchId, int vendorId)
        //{
        //    var Data = (from currentBalance in _repository.GetAll().AsQueryable().Where(x => x.BranchId == branchId)
        //                join item in _itemService.GetAll().AsQueryable() on currentBalance.ItemId equals item.BaseId
        //                join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
        //                join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
        //                join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
        //                join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
        //                join branch in _branchService.GetAll().AsQueryable() on currentBalance.BranchId equals branch.BaseId
        //                //join package in _packageService.GetAll().AsQueryable() on currentBalance.PackageId equals package.BaseId  --------->> fuck area
        //                group new { item, currentBalance, mainItem, subItem, section, branch/*, package*/ } by new { itemId = item.BaseId, item.NameArab, item.NameEng, SectionId = section.BaseId, section.SectionName, subItemId = subItem.BaseId, subItem.SubItemName, MainItemId = mainItem.BaseId, mainItem.MainItemName, /*PackageId = package.BaseId, PackageName = package.NameArab,*/ item.SafeQuantity, item.AskQuantity, VendorId = vendor.BaseId } into g

        //                select new DeficiencyReportDto
        //                {
        //                    AskQuantity = g.Key.AskQuantity,
        //                    BalanceQuantity = g.Sum(x => x.currentBalance.BalanceQuantity),
        //                    ItemId = g.Key.itemId,
        //                    ItemName = g.Key.NameArab,
        //                    ItemNameEng = g.Key.NameEng,
        //                    MainItemName = g.Key.MainItemName,
        //                    //PackageId = g.Key.PackageId, --------->> fuck area
        //                    //PackageName = g.Key.PackageName, --------->> fuck area
        //                    SafeQuantity = g.Key.SafeQuantity,
        //                    SectionName = g.Key.SectionName,
        //                    SubItemName = g.Key.SubItemName,
        //                    VendorId = g.Key.VendorId
        //                }).AsQueryable();
        //    Data = vendorId > 0 ? Data.Where(x => x.VendorId == vendorId) : Data;
        //    return Data;


        //}


        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public IQueryable<DeficiencyReportDto> DeficiencyOnComapnyStage(DateTime? FilterExpireDate, int vendorId)
        //{
        //    var Data = (from currentBalance in _repository.GetAll().AsQueryable().Where(x => FilterExpireDate == null ? (x.BranchId > 0) : (x.ExpireDate <= FilterExpireDate))
        //                join item in _itemService.GetAll().AsQueryable() on currentBalance.ItemId equals item.BaseId
        //                join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
        //                join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
        //                join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
        //                join branch in _branchService.GetAll().AsQueryable() on currentBalance.BranchId equals branch.BaseId
        //                //join package in _packageService.GetAll().AsQueryable() on currentBalance.PackageId equals package.BaseId --------->> fuck area
        //                join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
        //                group new { item, currentBalance, mainItem, subItem, section, branch/*, package*/ } by new { itemId = item.BaseId, item.NameArab, item.NameEng, SectionId = section.BaseId, section.SectionName, subItemId = subItem.BaseId, subItem.SubItemName, MainItemId = mainItem.BaseId, mainItem.MainItemName, /*PackageId = package.BaseId, PackageName = package.NameArab,*/ item.SafeQuantity, item.AskQuantity, vendorId = vendor.BaseId } into g

        //                select new DeficiencyReportDto
        //                {
        //                    AskQuantity = g.Key.AskQuantity,
        //                    BalanceQuantity = g.Sum(x => x.currentBalance.BalanceQuantity),
        //                    ItemId = g.Key.itemId,
        //                    ItemName = g.Key.NameArab,
        //                    ItemNameEng = g.Key.NameEng,
        //                    MainItemName = g.Key.MainItemName,
        //                    //PackageId = g.Key.PackageId, --------->> fuck area
        //                    //PackageName = g.Key.PackageName, --------->> fuck area
        //                    SafeQuantity = g.Key.SafeQuantity,
        //                    SectionName = g.Key.SectionName,
        //                    SubItemName = g.Key.SubItemName,
        //                    VendorId = g.Key.vendorId
        //                }).AsQueryable();

        //    Data = vendorId > 0 ? Data.Where(x => x.VendorId == vendorId) : Data;
        //    return Data;


        //}


        //GetCurrentBalanceByItemId
        //public IQueryable<ItemCurrentBalanceVm> GetCurrentBalanceByItemId(int itemId)
        //{
        //    var data = _repository.GetAll().AsQueryable().Where(w => w.ItemId == itemId).Select(x => new ItemCurrentBalanceVm
        //    {
        //        BaseId = x.BaseId,
        //        BranchId = x.BranchId,
        //        ItemId = x.ItemId,
        //        ExpireDate = x.ExpireDate,
        //        BranchName = x.Branch.Name_Arab,
        //        ItemName = x.Item.NameArab,
        //        ConsumerPrice = x.ConsumerPrice,
        //        BatchNumber = x.BatchNumber,
        //        BalanceQuantity = x.BalanceQuantity
        //    });
        //    return data;
        //}

        public IQueryable<ItemOpenBalanceStockReport> GetitemCurrentBalancesForStockReport(int[] BranchesList, bool IsGrouped, int vendorId)
        {
            return IsGrouped == true ? GetGroupedStockReport(BranchesList, vendorId) : GetDetailedStockReport(BranchesList, vendorId);
        }

        // بتجيب رصيد المخزن مجمع
        public IQueryable<ItemOpenBalanceStockReport> GetGroupedStockReport(int[] BranchesList, int vendorId)
        {
            var itemCurrentBalance = (from ItemCurrentBalances in _repository.GetAll().AsQueryable()
                                       join item in _itemService.GetAll().AsQueryable() on ItemCurrentBalances.ItemId equals item.BaseId
                                       join itemPackage in _itemPackageService.GetAll().AsQueryable() on ItemCurrentBalances.ItemPackageId equals itemPackage.BaseId
                                       join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                                       join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
                                       join itemCost in _itemCostService.GetAll().AsQueryable() on ItemCurrentBalances.ItemId equals itemCost.ItemId
                                       where BranchesList.Contains(ItemCurrentBalances.BranchId)
                                       group new
                                       {
                                           ItemCurrentBalances,
                                           ItemCurrentBalances.Item,
                                           ItemCurrentBalances.Item.MainItem,
                                           ItemCurrentBalances.Item.Section,
                                           ItemCurrentBalances.Item.SubItem,
                                           ItemCurrentBalances.Branch,
                                           item,
                                           package,
                                           vendor,
                                           itemCost
                                       } by new
                                       {
                                           ItemCurrentBalances.ItemId,
                                           ItemCurrentBalances.Item.NameArab,
                                           ItemCurrentBalances.Item.NameEng,
                                           ItemCurrentBalances.Item.MainItem.MainItemName,
                                           ItemCurrentBalances.Item.SubItem.SubItemName,
                                           ItemCurrentBalances.Item.Section.SectionName,
                                           item.VendorId
                                       } into g
                                       select new ItemOpenBalanceStockReport
                                       {
                                           ItemId = g.Key.ItemId,
                                           BalanceQuantity = g.Sum(x => x.ItemCurrentBalances.BalanceQuantity),
                                           ItemName = g.Key.NameArab,
                                           ItemNameEng = g.Key.NameEng,
                                           MainItemName = g.Key.MainItemName,
                                           SubItemName = g.Key.SubItemName,
                                           SectionName = g.Key.SectionName,
                                           VendorId = g.Key.VendorId
                                       }).OrderBy(x => x.ItemId);

            itemCurrentBalance = (IOrderedQueryable<ItemOpenBalanceStockReport>)(vendorId > 0 ? itemCurrentBalance.Where(x => x.VendorId == vendorId) : itemCurrentBalance);

            return itemCurrentBalance;

        }

        //بتجيب رصيد المخزن تفصيلى
        public IQueryable<ItemOpenBalanceStockReport> GetDetailedStockReport(int[] BranchesList, int vendorId)
        {

            var itemCurrentBalance = (from itemCurrent in _repository.GetAll().AsQueryable()
                                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on itemCurrent.ItemPackageId equals itemPackage.BaseId
                                      join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                                      join branch in _branchService.GetAll().AsQueryable() on itemCurrent.BranchId equals branch.BaseId
                                      join item in _itemService.GetAll().AsQueryable() on itemCurrent.ItemId equals item.BaseId
                                      join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
                                      join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                                      join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                                      join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                                      join itemCost in _itemCostService.GetAll().AsQueryable() on new { itemCurrent.ItemId, itemCurrent.BranchId } equals new { itemCost.ItemId, itemCost.BranchId }
                                      where BranchesList.Contains(branch.BaseId)
                                      select new ItemOpenBalanceStockReport
                                      {
                                          BalanceQuantity = itemCurrent.BalanceQuantity,
                                          BatchNumber = itemCurrent.BatchNumber,
                                          BranchId = itemCurrent.BranchId,
                                          ConsumerPrice = itemCurrent.ConsumerPrice,
                                          CostValue = itemCost.CostValue,
                                          ExpireDate = itemCurrent.ExpireDate,
                                          ItemId = itemCurrent.ItemId,
                                          BranchName = branch.Name_Arab,
                                          ItemName = item.NameArab,
                                          ItemNameEng = item.NameEng,
                                          MainItemId = mainItem.BaseId,
                                          MainItemName = mainItem.MainItemName,
                                          SectionId = section.BaseId,
                                          SectionName = section.SectionName,
                                          SubItemId = subItem.BaseId,
                                          SubItemName = subItem.SubItemName,
                                          StockDate = itemCurrent.ActionDate.GetValueOrDefault(),
                                          VendorId = item.VendorId,
                                          VendorName = vendor.NameArab,
                                          ItemPackageId = itemPackage.BaseId,
                                          PackageName = package.NameArab
                                      }).OrderBy(x => x.ItemId);

            if (vendorId > 0)
            {
                itemCurrentBalance = (IOrderedQueryable<ItemOpenBalanceStockReport>)itemCurrentBalance.Where(x => x.VendorId == vendorId);
            }
            return itemCurrentBalance;
        }

        public IEnumerable<ItemOpenBalanceVm> GetItemOpenBalanceForStockOut(int itemId, int requestId, int BranchId, int itemPackageId)
        {

            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 19 && x.Status == 31 && (x.RequestDefId == 15 || x.RequestDefId == 16) && x.RequestId != requestId).ToList();
            var stockHeaders = new List<StockOutHeader>();
            var stockDetails = new List<StockOutDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 15)
                {
                    var stockHeader = JsonConvert.DeserializeObject<StockOutHeader>(item.RequestContent);
                    stockHeader.BaseId = item.RequestId;
                    stockHeaders.Add(stockHeader);
                }
                if (item.RequestDefId == 16)
                {

                    var stockDetail = JsonConvert.DeserializeObject<StockOutDetail>(item.RequestContent);
                    stockDetail.StockOutHeaderId = item.RequestId;
                    stockDetails.Add(stockDetail);
                }
            }


            var joinData = from head in stockHeaders
                           join detail in stockDetails on head.BaseId equals detail.StockOutHeaderId
                           group new { head, detail } by new
                           {
                               head.BranchId,
                               detail.ItemPackageId, //----------->>> fuck area
                               detail.ItemId,
                               detail.ExpireDate,
                               detail.BatchNumber,
                               detail.ConsumerPrice
                           } into g
                           select new
                           {
                               BranchId = g.Key.BranchId,
                               ItemPackageId = g.Key.ItemPackageId, //----------->>> fuck area
                               ItemId = g.Key.ItemId,
                               ExpireDate = g.Key.ExpireDate,
                               BatchNumber = g.Key.BatchNumber,
                               ConsumerPrice = g.Key.ConsumerPrice,
                               Quantity = g.Sum(x => x.detail.Quantity)
                           };


            var items = from currBalance in _repository.GetAll().AsQueryable().Where(e => e.ItemId == itemId && e.BranchId == BranchId && e.ItemPackageId == itemPackageId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService, n.ItemPackageId, n.ItemId, n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                ConsumerPrice = n.ConsumerPrice,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                BalanceQuantity = n.BalanceQuantity,
                BatchNumber = n.BatchNumber,
                BranchId = n.BranchId,
            })
                        join itemPackge in _itemPackageService.GetAll().ToList() on currBalance.ItemPackageId equals itemPackge.BaseId
                        join pack in _packageService.GetAll().ToList() on itemPackge.PackageId equals pack.BaseId
                        from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == currBalance.ItemId).ToList()
                        join branch in _branchService.GetAll().ToList() on currBalance.BranchId equals branch.BaseId
                        from itemCost in _itemCostService.GetAll().AsQueryable().Where(x => x.ItemId == currBalance.ItemId && x.BranchId == currBalance.BranchId /*&& x.ItemPackageId == itemPackageId*/).ToList().DefaultIfEmpty() //--------->>cost area
                        select new ItemOpenBalanceVm()
                        {
                            BaseId = currBalance.BaseId,
                            ItemId = currBalance.ItemId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            BranchId = currBalance.BranchId,
                            BranchName = branch.Name_Arab,
                            ExpireDate = currBalance.ExpireDate,
                            ConsumerPrice = currBalance.ConsumerPrice,
                            CostPrice = itemCost.CostValue,
                            ItemPackageId = currBalance.ItemPackageId, //--------->> fuck area
                            PackageName = pack.NameArab, //--------->> fuck area
                            BalanceQuantity = GetBalanceForItem(currBalance.ItemId, currBalance.ItemPackageId, currBalance.BranchId, currBalance.PriceOfLevel1), //------>> price area
                            // SellOrderQuantity = 0,
                            BonusReceived = 0,
                            BatchNumber = currBalance.BatchNumber,
                            NoVat = branch.BranchClassificationId == 2 ? true : item.NoVat
                        };


            var data = from item in items.AsEnumerable()
                       from stockOut in joinData.Where(x => x.ItemId == item.ItemId
                                                           && x.ExpireDate == item.ExpireDate
                                                           && x.BatchNumber == item.BatchNumber && x.ConsumerPrice == item.ConsumerPrice
                                                           && x.BranchId == item.BranchId
                                                           && x.ItemPackageId == item.ItemPackageId).DefaultIfEmpty() //----------->>> fuck area
                       select new ItemOpenBalanceVm()
                       {
                           BaseId = item.BaseId,
                           ItemId = item.ItemId,
                           ItemName = item.ItemName,
                           ItemNameEng = item.ItemNameEng,
                           OpenQuantity = item.OpenQuantity,
                           BranchId = item.BranchId,
                           BranchName = item.BranchName,
                           ExpireDate = item.ExpireDate,
                           ConsumerPrice = item.ConsumerPrice,
                           StockDate = item.StockDate,
                           CostPrice = item.CostPrice,
                           ItemPackageId = item.ItemPackageId,
                           PackageName = item.PackageName,
                           BalanceQuantity = stockOut == null ? item.BalanceQuantity : item.BalanceQuantity - stockOut.Quantity,
                           // SellOrderQuantity = 0,
                           BonusReceived = 0,
                           BatchNumber = item.BatchNumber,
                           NoVat = item.NoVat,
                           BonusQuantity = 0
                       };


            return data;
        }

        //GetBalanceAfterAllDeduction
        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public BalanceAfterDeductionDto GetBalanceAfterDeduction(BalanceAfterDeductionDto balance)
        //{
        //    var stockQuantity = _repository.GetAll().AsQueryable()
        //        .Where(x => x.ItemId == balance.ItemId && x.ExpireDate == balance.ExpireDate &&
        //                    x.BatchNumber == balance.BatchNumber && x.ConsumerPrice == balance.ConsumerPrice /*&& x.PackageId == balance.PackageId*/).Sum(s => s.BalanceQuantity); //--------->> fuck area

        //    return new BalanceAfterDeductionDto { Quantity = stockQuantity - balance.Quantity };
        //}


        public List<NewItemBalanceVM> UpdateItemBalance(List<NewItemBalanceVM> item, int requestDefId)
        {

            foreach (var itm in item)
            {
                if (itm.BalanceBaseId.GetValueOrDefault() == 0)
                {
                    ItemCurrentBalance currentBalance = new ItemCurrentBalance()  //AddCurrentBalanceForTheFirstTime
                    {
                        BaseId = _repository.GetMaxId(),
                        BranchId = itm.BranchId,
                        ItemId = itm.ItemId,
                        BalanceQuantity = (requestDefId == 3 || requestDefId == 13 || requestDefId == 25) ? itm.Quantity : itm.Quantity * -1,
                        ExpireDate = itm.ExpireDate,
                        ConsumerPrice = itm.ConsumerPrice,
                        BatchNumber = itm.BatchNumber,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        ItemPackageId = itm.ItemPackageId //--------->> fuck area
                    };
                    _repository.Insert(currentBalance);
                    _repository.SaveChanges();
                    _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(currentBalance));

                }
                else
                {
                    var oldCurrentHeader = SerializeObject(_repository.Get(itm.BalanceBaseId.GetValueOrDefault()));

                    var currentBalInDb = _repository.Get(itm.BalanceBaseId.GetValueOrDefault());
                    if (currentBalInDb != null)
                    {
                        currentBalInDb.BranchId = itm.BranchId;
                        currentBalInDb.ItemId = itm.ItemId;
                        currentBalInDb.BalanceQuantity = (requestDefId == 3 || requestDefId == 13 || requestDefId == 25) ? itm.CurrentBalance + itm.Quantity : itm.CurrentBalance - itm.Quantity;
                        currentBalInDb.ExpireDate = itm.ExpireDate;
                        currentBalInDb.ConsumerPrice = itm.ConsumerPrice;
                        currentBalInDb.BatchNumber = itm.BatchNumber;
                        currentBalInDb.ActionDate = DateTime.Now;
                        currentBalInDb.ActionType = "U";
                        currentBalInDb.ItemPackageId = itm.ItemPackageId; //--------->> fuck area

                        _repository.Update(currentBalInDb);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCurrentBalances, oldCurrentHeader, SerializeObject(currentBalInDb));
                    }
                }

            }

            return item;


        }

        public IQueryable<StockCostReportDto> GetStockCostBalances(int[] BranchesList)
        {
            var itemCurrentBalance = (from itemCurrent in _repository.GetAll().AsQueryable()
                                      join branch in _branchService.GetAll().AsQueryable() on itemCurrent.BranchId equals branch.BaseId
                                      join item in _itemService.GetAll().AsQueryable() on itemCurrent.ItemId equals item.BaseId
                                      join itemCost in _itemCostService.GetAll().AsQueryable() on new { itemCurrent.ItemId, itemCurrent.BranchId } equals new { itemCost.ItemId, itemCost.BranchId }
                                      where BranchesList.Contains(branch.BaseId)
                                      group new { itemCurrent, branch, item, itemCost } by new { itemCurrent.ItemId, item.NameArab, item.NameEng, itemCost.CostValue, itemCurrent.ConsumerPrice } into g
                                      select new StockCostReportDto
                                      {
                                          ItemId = g.Key.ItemId,
                                          ItemName = g.Key.NameArab,
                                          ItemNameEng = g.Key.NameEng,
                                          ItemCost = g.Key.CostValue,
                                          ConsumerPrice = g.Key.ConsumerPrice,
                                          CurrentBalance = g.Sum(x => x.itemCurrent.BalanceQuantity),
                                          ExpectedDiscount = g.Key.ConsumerPrice != 0 ? Math.Round(((g.Key.ConsumerPrice - g.Key.CostValue) / g.Key.ConsumerPrice) * 100, 2) : 0,
                                          TotalConsumerPrice = Math.Round(g.Sum(x => x.itemCurrent.BalanceQuantity) * g.Key.ConsumerPrice, 2),
                                          TotalNetValue = Math.Round(g.Sum(x => x.itemCurrent.BalanceQuantity) * g.Key.CostValue, 2)
                                      }).OrderBy(x => x.ItemId);
            return itemCurrentBalance;
        }

        public void UpdateItemCostIfZeroBalance()
        {
            var data =
                (from balance in _repository.GetAll().AsQueryable()
                 from cost in _itemCostService.GetAll().AsQueryable()
                     .Where(x => x.ItemId == balance.ItemId && x.BranchId == balance.BranchId /*&& x.ItemPackageId == balance.ItemPackageId*/) //--------->>cost area
                 group new { balance, cost } by new { balance.BranchId, balance.ItemId, cost.CostValue, balance.ItemPackageId }
                into g
                 where g.Sum(s => s.balance.BalanceQuantity) == 0 && g.Key.CostValue > 0
                 select new NewItemBalanceVM
                 {
                     ItemId = g.Key.ItemId,
                     BranchId = g.Key.BranchId,
                     CurrentBalance = g.Sum(s => s.balance.BalanceQuantity),
                     CostPrice = g.Key.CostValue,
                     ItemPackageId = g.Key.ItemPackageId
                 }).ToList();

            if (data.Any())
            {
                foreach (var item in data)
                {
                    if (item.CurrentBalance == 0 && item.CostPrice > 0)
                    {
                        var balance = _itemCostService.GetAll().AsQueryable().FirstOrDefault(w => w.ItemId == item.ItemId && w.BranchId == item.BranchId /*&& w.ItemPackageId == item.ItemPackageId*/); //--------->>cost area

                        if (balance != null)
                        {
                            var oldCost = SerializeObject(balance);

                            balance.CostValue = 0;
                            _itemCostService.Update(balance);
                            _logService.AddLog(LogData.ItemCosts, oldCost, SerializeObject(balance));
                        }
                    }
                }
            }
        }

        public SuccessMessageDto UpdatePricesInCurrentBalance(List<SendItemPriceHistory> data, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (data.Any())
            {
                foreach (var item in data)
                {
                    var currentBalance = _repository.Get(item.BaseId);
                    var oldCurrentHeader = SerializeObject(currentBalance);

                    currentBalance.ConsumerPrice = item.NewConsumerPrice;
                    _repository.Update(currentBalance);
                    _repository.SaveChanges();

                    _logService.AddLog(LogData.ItemCurrentBalances, oldCurrentHeader, SerializeObject(currentBalance));

                }
                successModel.Success = true;
                successModel.Message = "تم تعديل أسعار الأرصدة بنجاح";
            }
            else
            {
                successModel.Success = false;
                successModel.Message = "عفواً لم يتم تحديث الأرصدة";
            }

            return successModel;
        }

        public int GetBalanceForItem(int itemId, int itemPackageId, int branchId, decimal level1Price)
        {
            var selectedItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == itemPackageId).FirstOrDefault().LevelId;

            var selItemPacakgeBal = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.ItemPackageId == itemPackageId && n.BranchId == branchId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService, n.ItemPackageId, n.ItemId, n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                BalanceQuantity = n.BalanceQuantity,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                ConsumerPrice = n.ConsumerPrice

            }).Where(n => n.PriceOfLevel1 == level1Price).FirstOrDefault();

            var selectedItemPackageBalance = selItemPacakgeBal != null ? selItemPacakgeBal.BalanceQuantity : 0;

            var balaceList = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.BranchId == branchId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService, n.ItemPackageId, n.ItemId, n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                ConsumerPrice = n.ConsumerPrice,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                BranchId = n.BranchId,
                BalanceQuantity = n.BalanceQuantity,
            }).Where(n => n.PriceOfLevel1 == level1Price);

            var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId < selectedItemPackageLevel && n.ItemId == itemId).ToList()
                        from balance in balaceList.Where(n => n.ItemPackageId == itemPackage.BaseId)
                        select new
                        {
                            LevelId = itemPackage.LevelId,
                            PackageCount = itemPackage.PackageCount,
                            Balance = balance.BalanceQuantity
                        }).ToList();

            //var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId < selectedItemPackageLevel && n.ItemId == itemId)
            //            from balance in _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.ItemPackageId == itemPackage.BaseId && n.BranchId == branchId && n.ConsumerPrice == price).DefaultIfEmpty()
            //            select new
            //            {
            //                LevelId = itemPackage.LevelId,
            //                PackageCount = itemPackage.PackageCount,
            //                Balance = balance.BalanceQuantity
            //            }).ToList();

            var t = list.Aggregate(0, (x, y) => (x + y.Balance) * y.PackageCount);
            var result = list.Aggregate(0, (x, y) => (x + y.Balance) * y.PackageCount) + selectedItemPackageBalance;

            //var result = list.Aggregate(1, (x, y) => x * ((y.Balance * y.PackageCount) == 0 ? 1 : (y.Balance * y.PackageCount))) + selectedItemPackageBalance;

            return result;
        }
        public void TransferItemBalance(NewItemBalanceVM2 bal)
        {
            // Validate input parameters
            if (bal == null)
                throw new ArgumentNullException(nameof(bal));

            if (bal.Quantity <= 0)
                throw new ArgumentException("Transfer quantity must be greater than zero.", nameof(bal.Quantity));

            using (var transaction = _repository.BeginTransaction())
            {
                try
                {
                    
                    var sourceBalances = _repository.GetAll()
                        .Where(b => b.BranchId == bal.BranchId
                                    && b.ItemId == bal.ItemId
                                    && b.BalanceQuantity > 0)
                        .OrderBy(b => b.ActionDate) 
                        .ToList();

                    var totalAvailable = sourceBalances.Sum(b => b.BalanceQuantity);
                    if (totalAvailable < bal.Quantity)
                    {
                        throw new InvalidOperationException("Insufficient balance to transfer.");
                    }

                    int remainingQty = bal.Quantity;

                    foreach (var sourceBalance in sourceBalances)
                    {
                        if (remainingQty <= 0)
                            break; // Transfer completed

                        int deductQty = Math.Min(sourceBalance.BalanceQuantity, remainingQty);

                        // Deduct the quantity from the source balance
                        sourceBalance.BalanceQuantity -= deductQty;
                        sourceBalance.ActionType = "U"; // Indicate an update action
                        _repository.Update(sourceBalance);
                        _repository.SaveChanges();

                        // Log the deduction
                        _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(sourceBalance));
                        var targetBalance = _repository.GetAll()
                            .FirstOrDefault(b => b.BranchId == bal.ToBranchId
                                                 && b.ItemId == bal.ItemId
                                                 && b.ConsumerPrice == sourceBalance.ConsumerPrice);

                        if (targetBalance != null)
                        {
                            targetBalance.BalanceQuantity += deductQty;
                            targetBalance.ActionType = "U";
                            _repository.Update(targetBalance);
                            _repository.SaveChanges();
                            _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(targetBalance));
                        }
                        else
                        {
                            // Insert a new target balance record since it doesn't exist
                            var newTargetBalance = new ItemCurrentBalance
                            {
                                BaseId = _repository.GetMaxId(), 
                                BranchId = bal.ToBranchId,
                                ItemId = bal.ItemId,
                                BalanceQuantity = deductQty,
                                ExpireDate = sourceBalance.ExpireDate, 
                                ConsumerPrice = sourceBalance.ConsumerPrice, 
                                BatchNumber = sourceBalance.BatchNumber,
                                ActionDate = DateTime.Now,
                                ActionType = "I", // Indicate an insert action
                                ItemPackageId = sourceBalance.ItemPackageId 
                            };

                            _repository.Insert(newTargetBalance);
                            _repository.SaveChanges();

                            _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(newTargetBalance));
                        }

                        // Decrease the remaining quantity by the deducted amount
                        remainingQty -= deductQty;
                    }

                    // Commit the transaction after successful transfer
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void HandleItemCost(NewItemBalanceVM2 bal)
        {
            var itemCost = _itemCostService.GetAll().Where(a=>a.ItemId == bal.ItemId && a.BranchId == bal.ToBranchId).FirstOrDefault();
            if (itemCost == null)
            {
                var BaseId = _itemCostService.GetMaxId();
                var itemCostNewBranch = new ItemCost();
                itemCostNewBranch.ItemId = bal.ItemId;
                itemCostNewBranch.BaseId = BaseId;
                itemCostNewBranch.BranchId = bal.ToBranchId;
                itemCostNewBranch.CostValue = bal.CostPrice;
                itemCostNewBranch.ActionDate = DateTime.Now;
                itemCostNewBranch.ActionType = "I";
                _itemCostService.Insert(itemCostNewBranch);
                
            }

        }
        public void DeductFromBalance(NewItemBalanceVM bal)
        {
            // الرصيد من اقل وحده
            var LowestLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId).Max(x => x.LevelId);
            var itemPackageLowestLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.LevelId == LowestLevel).FirstOrDefault();
            var priceOfLevel1 = _itemPackageService.GetPriceOfLevel1(bal.ItemPackageId, bal.Price, bal.ItemId);
            var BalanceOfLowestLevel = GetBalanceForItem(bal.ItemId, itemPackageLowestLevel.BaseId, bal.BranchId, priceOfLevel1); ///-------- price area

            // الكميه المباعه من اقل وحده
            var selectedItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == bal.ItemPackageId).FirstOrDefault().LevelId;
            var quantityOfLowestUnitInBal = _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId >= selectedItemPackageLevel && n.ItemId == bal.ItemId).ToList().Aggregate(1, (x, y) => (x * y.PackageCount));
            var outQuantity = bal.Quantity * quantityOfLowestUnitInBal;

            var reminder = BalanceOfLowestLevel - outQuantity;  //--------price area

            var balnceList = _repository.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.BranchId == bal.BranchId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService, n.ItemPackageId, n.ItemId, n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                ConsumerPrice = n.ConsumerPrice,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                BranchId = n.BranchId,
                BalanceQuantity = n.BalanceQuantity,
            }).Where(n => n.PriceOfLevel1 == priceOfLevel1);

            var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId).ToList()
                        from balance in balnceList.Where(n => n.ItemPackageId == itemPackage.BaseId).DefaultIfEmpty()
                        select new DeductBalanceViewModel
                        {
                            ItemPackageId = itemPackage.BaseId,
                            LevelId = itemPackage.LevelId,
                            PackageCount = itemPackage.PackageCount,
                            Balance = balance != null ? balance.BalanceQuantity : 0,
                            BalanceBaseId = balance != null ? balance.BaseId : 0,
                        }).ToList();

            //var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId)
            //            from balance in _repository.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.ItemPackageId == itemPackage.BaseId && n.BranchId == bal.BranchId).DefaultIfEmpty()
            //            select new DeductBalanceViewModel
            //            {
            //                ItemPackageId = itemPackage.BaseId,
            //                LevelId = itemPackage.LevelId,
            //                PackageCount = itemPackage.PackageCount,
            //                Balance = balance.BalanceQuantity,
            //                BalanceBaseId = balance != null ? balance.BaseId : 0,
            //            }).ToList();

            foreach (var row in list.OrderBy(n => n.LevelId))
            {
                var packCount = _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId >= row.LevelId && n.ItemId == bal.ItemId).ToList().Aggregate(1, (x, y) => (x * y.PackageCount));

                if (reminder / packCount == 0)
                {
                    row.Balance = reminder;
                    reminder = 0;
                    bal.Quantity = 0;
                }
                else
                {
                    row.Balance = reminder / packCount;
                }
                reminder = reminder % packCount;

                if (row.BalanceBaseId == 0)
                {
                    ItemCurrentBalance currentBalance = new ItemCurrentBalance()  //AddCurrentBalanceForTheFirstTime
                    {
                        BaseId = _repository.GetMaxId(),
                        BranchId = bal.BranchId,
                        ItemId = bal.ItemId,
                        BalanceQuantity = row.Balance,
                        ExpireDate = bal.ExpireDate,
                        ConsumerPrice = priceOfLevel1 / _itemPackageService.QuantityOfItemPackageInLevel1(row.ItemPackageId, bal.ItemId),
                        BatchNumber = bal.BatchNumber,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        ItemPackageId = row.ItemPackageId
                    };
                    _repository.Insert(currentBalance);
                    _repository.SaveChanges();
                    _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(currentBalance));

                }
                else
                {
                    var oldCurrentHeader = SerializeObject(_repository.Get(row.BalanceBaseId));

                    var currentBalInDb = _repository.Get(row.BalanceBaseId);
                    if (currentBalInDb != null)
                    {
                        currentBalInDb.BalanceQuantity = row.Balance;
                        currentBalInDb.ActionDate = DateTime.Now;
                        currentBalInDb.ActionType = "U";

                        _repository.Update(currentBalInDb);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCurrentBalances, oldCurrentHeader, SerializeObject(currentBalInDb));
                    }
                }

            }
        }
        public void DeductAndTransferFromBalance(NewTranferedItemBalanceVM bal)
        {
            // الرصيد من اقل وحده
            var LowestLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId).Max(x => x.LevelId);
            var itemPackageLowestLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.LevelId == LowestLevel).FirstOrDefault();
            var priceOfLevel1 = _itemPackageService.GetPriceOfLevel1(bal.ItemPackageId, bal.Price, bal.ItemId);
            var BalanceOfLowestLevel = GetBalanceForItem(bal.ItemId, itemPackageLowestLevel.BaseId, bal.BranchId, priceOfLevel1); ///-------- price area

            // الكميه المباعه من اقل وحده
            var selectedItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == bal.ItemPackageId).FirstOrDefault().LevelId;
            var quantityOfLowestUnitInBal = _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId >= selectedItemPackageLevel && n.ItemId == bal.ItemId).ToList().Aggregate(1, (x, y) => (x * y.PackageCount));
            var outQuantity = bal.Quantity * quantityOfLowestUnitInBal;

            var reminder = BalanceOfLowestLevel - outQuantity;  //--------price area

            var balnceList = _repository.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.BranchId == bal.BranchId).ToList().Select(n => new ItemCurrentBalanceVm(_itemPackageService, n.ItemPackageId, n.ItemId, n.ConsumerPrice)
            {
                BaseId = n.BaseId,
                ConsumerPrice = n.ConsumerPrice,
                ItemId = n.ItemId,
                ItemPackageId = n.ItemPackageId,
                BranchId = n.BranchId,
                BalanceQuantity = n.BalanceQuantity,
            }).Where(n => n.PriceOfLevel1 == priceOfLevel1);

            var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId).ToList()
                        from balance in balnceList.Where(n => n.ItemPackageId == itemPackage.BaseId).DefaultIfEmpty()
                        select new DeductBalanceViewModel
                        {
                            ItemPackageId = itemPackage.BaseId,
                            LevelId = itemPackage.LevelId,
                            PackageCount = itemPackage.PackageCount,
                            Balance = balance != null ? balance.BalanceQuantity : 0,
                            BalanceBaseId = balance != null ? balance.BaseId : 0,
                        }).ToList();

            //var list = (from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId)
            //            from balance in _repository.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId && n.ItemPackageId == itemPackage.BaseId && n.BranchId == bal.BranchId).DefaultIfEmpty()
            //            select new DeductBalanceViewModel
            //            {
            //                ItemPackageId = itemPackage.BaseId,
            //                LevelId = itemPackage.LevelId,
            //                PackageCount = itemPackage.PackageCount,
            //                Balance = balance.BalanceQuantity,
            //                BalanceBaseId = balance != null ? balance.BaseId : 0,
            //            }).ToList();

            foreach (var row in list.OrderBy(n => n.LevelId))
            {
                var packCount = _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId >= row.LevelId && n.ItemId == bal.ItemId).ToList().Aggregate(1, (x, y) => (x * y.PackageCount));

                if (reminder / packCount == 0)
                {
                    row.Balance = reminder;
                    reminder = 0;
                    bal.Quantity = 0;
                }
                else
                {
                    row.Balance = reminder / packCount;
                }
                reminder = reminder % packCount;

                if (row.BalanceBaseId == 0)
                {
                    ItemCurrentBalance currentBalance = new ItemCurrentBalance()  //AddCurrentBalanceForTheFirstTime
                    {
                        BaseId = _repository.GetMaxId(),
                        BranchId = bal.BranchId,
                        ItemId = bal.ItemId,
                        BalanceQuantity = row.Balance,
                        ExpireDate = bal.ExpireDate,
                        ConsumerPrice = bal.Price,
                        BatchNumber = bal.BatchNumber,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        ItemPackageId = row.ItemPackageId
                    };
                    _repository.Insert(currentBalance);
                    _repository.SaveChanges();
                    _logService.AddLog(LogData.ItemCurrentBalances, null, SerializeObject(currentBalance));

                }
                else
                {
                    var oldCurrentHeader = SerializeObject(_repository.Get(row.BalanceBaseId));

                    var currentBalInDb = _repository.Get(row.BalanceBaseId);
                    if (currentBalInDb != null)
                    {
                        currentBalInDb.BalanceQuantity = row.Balance;
                        currentBalInDb.ActionDate = DateTime.Now;
                        currentBalInDb.ActionType = "U";

                        _repository.Update(currentBalInDb);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCurrentBalances, oldCurrentHeader, SerializeObject(currentBalInDb));
                    }
                }

            }
        }
    }
}
