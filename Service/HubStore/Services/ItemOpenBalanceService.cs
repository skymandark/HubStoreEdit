using System.Linq;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.MedicalStore.Services
{
    public class ItemOpenBalanceService : BaseService<ItemOpenBalance>, IItemOpenBalanceService
    {
        private readonly IItemService _itemService;
        private readonly IRequestService _requestService;
        private readonly IPackageService _packageService;
        private readonly IBranchService _branchService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly ISystemUtilityService _systemUtilityService;

        public ItemOpenBalanceService(IRepository<ItemOpenBalance> repository, IItemService itemService, IRequestService requestService, IPackageService packageService, IBranchService branchService, ISectionService sectionService, ISystemUtilityService systemUtilityService, IMainItemService mainItemService, ISubItemService subItemService) : base(repository)
        {
            _itemService = itemService;
            _requestService = requestService;
            _systemUtilityService = systemUtilityService;
            _branchService = branchService;
            _packageService = packageService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _sectionService = sectionService;
        }

        public IQueryable<AllItemBalancesVm> GetAllItemBalances()
        {
            var mainItems = _itemService.GetAll().AsQueryable().Select(x => new AllItemBalancesVm()
            {
                BaseId = x.BaseId,
                MainItemName = x.MainItem.MainItemName,
                SubItemName = x.SubItem.SubItemName,
                BuyMainPackageName = x.BuyMainPackage.NameArab,
                BuySubPackageCount = x.BuySubPackageCount,
                BuySubPackageName = x.BuySubPackage.NameArab,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                Notes = x.Notes,
                SectionName = x.Section.SectionName,
                BuyTradeTypeName = x.BuyTradeType.NameArab,
                TotalCost = x.TotalCost,
                UnitPrice = x.UnitPrice,
                NoVat = x.NoVat,
                BasicPrice = x.BasicPrice,
                ConsumerPrice = x.CustomerPrice,
                AverageQuantityPeriodDays = x.AverageQuantityPeriodDays,
                MainDiscount = x.MainDiscount,
                MinQuantity = x.MinQuantity,
                CoverageDays = x.CoverageDays,
                NoReplenishment = x.NoReplenishment,
                OrderMaxQuantity = x.OrderMaxQuantity,
                OrderMinQuantity = x.OrderMinQuantity,
                BuySubPackageId = x.BuySubPackageId.GetValueOrDefault()

            });
            return mainItems;
        }

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public IQueryable<ItemOpenBalanceVm> GetItemOpenBalance()
        //{
        //    var data = _repository.GetAll().AsQueryable().Select(x => new ItemOpenBalanceVm()
        //    {
        //        BaseId = x.BaseId,
        //        ItemId = x.ItemId,
        //        ItemName = x.Item.NameArab,
        //        OpenQuantity = x.OpenQuantity,
        //        BranchId = x.BranchId,
        //        BranchName = x.Branch.Name_Arab,
        //        ExpireDate = x.ExpireDate,
        //        ConsumerPrice = x.ConsumerPrice,
        //        StockDate = x.StockDate,
        //        CostPrice = x.CostPrice,
        //        //PackageId = x.PackageId, ----------->>> area
        //        PackageName = x.Package.NameArab,
        //        BalanceQuantity = x.BalanceQuantity,
        //        SellOrderQuantity = 0,
        //        BonusReceived = 0,
        //        BatchNumber = x.BatchNumber
        //    });
        //    return data;
        //}




        //public IQueryable<ItemOpenBalanceStockReport> GetItemOpenBaslancesForStockReport(int BranchId)
        //{

        //    var itemOpenBalance = _repository.GetAll().AsQueryable().Where(x => x.BranchId == BranchId).Select(x => new ItemOpenBalanceStockReport
        //    {
        //        BalanceQuantity = x.BalanceQuantity,
        //        BatchNumber = x.BatchNumber,
        //        BranchId = x.BranchId,
        //        ConsumerPrice = x.ConsumerPrice,
        //        CostPrice = x.CostPrice,
        //        ExpireDate = x.ExpireDate,
        //        ItemId = x.ItemId,
        //        PackageId = x.PackageId,
        //        OpenQuantity = x.OpenQuantity,
        //        StockDate = x.StockDate,
        //        PackageName = _packageService.GetAll().AsQueryable().Where(y => y.BaseId == x.PackageId).Select(y => y.NameArab).FirstOrDefault(),
        //        BranchName = _branchService.GetAll().AsQueryable().Where(y => y.BaseId == BranchId).Select(y => y.Name_Arab).FirstOrDefault(),
        //        ItemName = _itemService.GetAll().AsQueryable().Where(y => y.BaseId == x.ItemId).Select(y => y.NameArab).FirstOrDefault(),
        //        MainItemId = x.Item.MainItemId,
        //        MainItemName = _mainItemService.GetAll().AsQueryable().Where(y => y.BaseId == x.Item.MainItemId).Select(y => y.MainItemName).FirstOrDefault(),
        //        SectionId = x.Item.SectionId,
        //        SectionName = _sectionService.GetAll().AsQueryable().Where(y => y.BaseId == x.Item.SectionId).Select(y => y.SectionName).FirstOrDefault(),
        //        SubItemId = x.Item.SubItemId,
        //        SubItemName = _subItemService.GetAll().AsQueryable().Where(y => y.BaseId == x.Item.SubItemId).Select(y => y.SubItemName).FirstOrDefault(),



        //    });

        //    return itemOpenBalance;
        //}



    }
}
