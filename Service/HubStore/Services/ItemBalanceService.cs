using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.Caching.Memory;
using PowerfulExtensions.Linq;

namespace Service.HubStore.Services
{
    public class ItemBalanceService : IItemBalanceService
    {
        private readonly IItemService _itemService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly ITransferOrderDetailService _transferOrderDetailService;
        private readonly IItemOpenBalanceService _itemOpenBalanceService;
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly ISupplierService _supplierService;
        private readonly IClientService _clientService;
        private readonly IBranchService _branchService;
        private readonly IItemPackageService _itemPackageService;
        private readonly IPackageService _packageService;
        private readonly IMemoryCache _cache;

        public ItemBalanceService(IItemService itemService, IStockInHeaderService stockInHeaderService,
            IStockInDetailService stockInDetailService, IStockOutHeaderService stockOutHeaderService,
            IStockOutDetailService stockOutDetailService, IStockOutReturnHeaderService stockOutReturnHeaderService,
            IStockOutReturnDetailService stockOutReturnDetailService, IItemOpenBalanceService itemOpenBalanceService,
            IItemCurrentBalanceService itemCurrentBalanceService, IPackageService packageService,
            ISupplierService supplierService, IClientService clientService, IBranchService branchService,
            IStockInReturnDetailService stockInReturnDetailService, IItemPackageService itemPackageService
            , IStockInReturnHeaderService stockInReturnHeaderService, ISectionService sectionService, IMainItemService mainItemService, ISubItemService subItemService, ITransferOrderHeaderService transferOrderHeaderService, ITransferOrderDetailService transferOrderDetailService, IMemoryCache cache)
        {
            _packageService = packageService;
            _itemPackageService = itemPackageService;
            _clientService = clientService;
            _branchService = branchService;
            _supplierService = supplierService;
            _itemService = itemService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _transferOrderDetailService = transferOrderDetailService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _itemOpenBalanceService = itemOpenBalanceService;
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _cache = cache;
        }

        public IEnumerable<ItemTransactionVM> ItemTransactionSheet(int ItemId, DateTime StartDate, DateTime EndDate, int branchId)
        {
            var trans = new List<ItemTransactionVM>();

            var OpenBalance = GetOpenBalance(StartDate, branchId, ItemId);
            var lowsetPackageBalance = 0;

            var GetStockInsPo = GetStockInsFromPo(StartDate, EndDate, ItemId, branchId);
            var GetStockInsTransfer = GetStockInsFromTransfer(StartDate, EndDate, ItemId, branchId);
            var StockInReturn = GetStockInReturns(StartDate, EndDate, ItemId, branchId);
            var stockOutsFromSellOrder = GetStockOutsFromSellOrder(StartDate, EndDate, ItemId, branchId);
            var stockOutsFromTransferOrder = GetStockOutsFromTransfer(StartDate, EndDate, ItemId, branchId);
            var stockOutsFromTransferOrderRecievied = GetStockOutsFromTransferReceived(StartDate, EndDate, ItemId, branchId);
            var stockOutReturn = GetStockOutReturn(StartDate, EndDate, ItemId, branchId);



            trans = (GetStockInsPo.ToList()).Union((GetStockInsTransfer.ToList())).Union(StockInReturn.ToList())
               .Union(stockOutsFromSellOrder.ToList()).Union(stockOutsFromTransferOrder.ToList()).Union(stockOutReturn.ToList()).Union(stockOutsFromTransferOrderRecievied.ToList()).OrderBy(x => x.ActionDate).ToList();

            trans.Insert(0, new ItemTransactionVM()
            {
                BaseId = 0,
                TransactionType = "رصيد",
                DocDate = StartDate,
                ItemId = 0,
                Remarks = "رصيد افتتاحي",
                InQuantity = 0,
                OutQuantity = 0,
                Balance = OpenBalance,
                SupplierClientId = 0,
                SupplierClientName = "",
                BranchId = branchId,
                BranchName = branchId > 0 ? _branchService.GetAll().AsQueryable().Where(x => x.BaseId == branchId)
                  .Select(y => y.Name_Arab).FirstOrDefault() : ""
            });


            for (int i = 1; i < trans.Count; i++)
            {
                lowsetPackageBalance = lowsetPackageBalance + _itemPackageService.ToLowestPackage(ItemId, trans[i].InQuantity, trans[i].ItemPackageId) - _itemPackageService.ToLowestPackage(ItemId, trans[i].OutQuantity, trans[i].ItemPackageId);

                OpenBalance = _itemPackageService.FromLowestPackage(ItemId, lowsetPackageBalance, trans[i].ItemPackageId);
                trans[i].Balance = OpenBalance;
            }

            var data = trans.Select(c => { c.UserData = c.UserData?.Split(';')[0]?.Split('=')[1]; return c; }).ToList();
            return data;
        }

        #region بتجيب الرصيد الأفتتاحى للصنف قبل تاريخ من
        public int GetOpenBalance(DateTime StartDate, int BranchId, int ItemId)
        {
            var BalanceP1 = _itemOpenBalanceService.GetAll().AsQueryable().Where(x => x.ItemId == ItemId && (BranchId > 0 ? x.BranchId == BranchId : x.BranchId > 0) && x.StockDate <= StartDate)
                   .Sum(x => x.OpenQuantity);

            var stockIns = (from StockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                           .Where(x => (x.DocDate.Date < StartDate.Date) && (BranchId > 0 ? x.BranchId == BranchId : x.BranchId > 0))
                            join StockInDetail in _stockInDetailService.GetAll().AsQueryable()
                                .Where(x => x.ItemId == ItemId) on StockInHeader.BaseId equals StockInDetail.StockInId
                            group StockInDetail by new { StockInDetail.ItemId, StockInDetail.ItemPackageId }
                           into g
                            select new
                            {
                                ItemPackageId = g.Key.ItemPackageId,
                                ItemId = g.Key.ItemId,
                                Quantity = g.Sum(n => n.BonusQuantity).GetValueOrDefault(),
                                QuantityOfLowestPackage = _itemPackageService.ToLowestPackage(g.Key.ItemId, g.Sum(n => n.BonusQuantity + n.QuantityReceived).GetValueOrDefault(), g.Key.ItemPackageId)
                            }).ToList();
            //g.Sum(x => x.QuantityReceived + x.BonusQuantity)).Sum().GetValueOrDefault();

            var TotalInRet = (from StockInRetHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                  .Where(x => (x.DocDate < StartDate) && (BranchId > 0 ? x.BranchId == BranchId : x.BranchId > 0))
                              join StockInRetDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                                  .Where(x => x.ItemId == ItemId) on StockInRetHeader.BaseId equals StockInRetDetail
                                  .StockInReturnHeaderId
                              group StockInRetDetail by new { StockInRetDetail.ItemId, StockInRetDetail.ItemPackageId }
              into g
                              select new
                              {
                                  ItemPackageId = g.Key.ItemPackageId,
                                  ItemId = g.Key.ItemId,
                                  Quantity = g.Sum(n => n.BonusQuantity).GetValueOrDefault(),
                                  QuantityOfLowestPackage = _itemPackageService.ToLowestPackage(g.Key.ItemId, g.Sum(n => n.BonusQuantity + n.Quantity).GetValueOrDefault(), g.Key.ItemPackageId)
                              }).ToList();
            //g.Sum(x => x.Quantity + x.BonusQuantity)).Sum().GetValueOrDefault();

            BalanceP1 = BalanceP1 + (stockIns.Sum(n => n.QuantityOfLowestPackage)) - (TotalInRet.Sum(n => n.QuantityOfLowestPackage));
            return BalanceP1;
        }
        #endregion

        #region بتجيب الرصيد الختامى للصنف ما بين تاريخ من و الى
        public int GetEndBalance(DateTime StartDate, DateTime EndDate, int BranchId, int ItemId)
        {
            var stockIns = (from StockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                           .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (BranchId > 0 ? x.BranchId == BranchId : x.BranchId > 0))
                            join StockInDetail in _stockInDetailService.GetAll().AsQueryable()
                                .Where(x => x.ItemId == ItemId) on StockInHeader.BaseId equals StockInDetail.StockInId
                            group StockInDetail by new { StockInDetail.ItemId, StockInDetail.ExpireDate, StockInDetail.BatchNumber }
                           into g
                            select g.Sum(x => x.QuantityReceived + x.BonusQuantity)).Sum().GetValueOrDefault();

            var TotalInRet = (from StockInRetHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                  .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && BranchId > 0 ? x.BranchId == BranchId : x.BranchId > 0)
                              join StockInRetDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                                  .Where(x => x.ItemId == ItemId) on StockInRetHeader.BaseId equals StockInRetDetail
                                  .StockInReturnHeaderId
                              group StockInRetDetail by new { StockInRetDetail.ItemId, StockInRetDetail.ExpireDate, StockInRetDetail.BatchNumber }
              into g
                              select g.Sum(x => x.Quantity + x.BonusQuantity)).Sum().GetValueOrDefault();

            var EndBalanceP1 = GetOpenBalance(StartDate, BranchId, ItemId) + (stockIns) - (TotalInRet);

            return EndBalanceP1;
        }

        #endregion

        #region بتجيب اذون الأستلام من امر شراء لصنف محدد ما بين فترة محددة سواء لفرع معين او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockInsFromPo(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var StockIn =
                      from StockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.TransferOrderId == null)
                          .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0))
                      from StockInDetail in _stockInDetailService.GetAll().AsQueryable()
                          .Where(x => x.StockInId == StockInHeader.BaseId && x.ItemId == ItemId)
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on StockInDetail.ItemPackageId equals itemPackage.BaseId
                      join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                      from Item in _itemService.GetAll().AsQueryable()
                          .Where(x => x.BaseId == StockInDetail.ItemId && x.BaseId == ItemId)
                      join branch in _branchService.GetAll().AsQueryable() on StockInHeader.BranchId equals branch.BaseId
                          into branchList
                      from branch in branchList.DefaultIfEmpty()
                      select new ItemTransactionVM()
                      {
                          BaseId = StockInHeader.BaseId,
                          TransactionType = "إستلام من أمر شراء",
                          TransactionTypeId = TransactionTypeData.StockIn,
                          DocDate = StockInHeader.DocDate,
                          ItemId = StockInDetail.ItemId,
                          Remarks = StockInHeader.Notes,
                          InQuantity = StockInDetail.QuantityReceived.GetValueOrDefault() +
                          StockInDetail.BonusReceived.GetValueOrDefault(),
                          OutQuantity = 0,
                          SupplierClientId = StockInHeader.SupplierId,
                          SupplierClientName = _supplierService.GetAll().AsQueryable()
                              .Where(y => y.BaseId == StockInHeader.SupplierId).Select(y => y.Name_Arab).FirstOrDefault(),
                          BranchId = branch.BaseId,
                          BranchName = branch.Name_Arab,
                          InBonusQuantity = StockInDetail.BonusQuantity.GetValueOrDefault(),
                          OutBonusQuantity = StockInDetail.BonusReceived.GetValueOrDefault(),
                          UserData = StockInHeader.UserDesc,
                          EntryDate = Convert.ToDateTime(StockInHeader.EntryDate),
                          ExpireDate = StockInDetail.ExpireDate,
                          BatchNumber = StockInDetail.BatchNumber,
                          ActionDate = StockInHeader.ActionDate.GetValueOrDefault(),

                          ItemPackageId = itemPackage.BaseId,
                          ItemPackageName = package.NameArab
                      };

            return StockIn;
        }
        #endregion

        #region بتجيب اذون الأستلام من طلب شراء لصنف محدد ما بين فترة محددة سواء لفرع معين او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockInsFromTransfer(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var StockIn =
                      from StockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.TransferOrderId != null)
                          .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0))
                      from StockInDetail in _stockInDetailService.GetAll().AsQueryable()
                          .Where(x => x.StockInId == StockInHeader.BaseId && x.ItemId == ItemId)
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on StockInDetail.ItemPackageId equals itemPackage.BaseId
                      join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                      from Item in _itemService.GetAll().AsQueryable()
                          .Where(x => x.BaseId == StockInDetail.ItemId && x.BaseId == ItemId)
                      join branch in _branchService.GetAll().AsQueryable() on StockInHeader.BranchId equals branch.BaseId
                          into branchList
                      from branch in branchList.DefaultIfEmpty()
                      select new ItemTransactionVM()
                      {
                          BaseId = StockInHeader.BaseId,
                          TransactionType = "إستلام من طلب شراء",
                          TransactionTypeId = TransactionTypeData.StockIn,
                          DocDate = StockInHeader.DocDate,
                          ItemId = StockInDetail.ItemId,
                          Remarks = StockInHeader.Notes,
                          InQuantity = StockInDetail.QuantityReceived.GetValueOrDefault() +
                          StockInDetail.BonusReceived.GetValueOrDefault(),
                          OutQuantity = 0,
                          SupplierClientId = StockInHeader.SupplierId,
                          SupplierClientName = _supplierService.GetAll().AsQueryable()
                              .Where(y => y.BaseId == StockInHeader.SupplierId).Select(y => y.Name_Arab).FirstOrDefault(),
                          BranchId = branch.BaseId,
                          BranchName = branch.Name_Arab,
                          InBonusQuantity = StockInDetail.BonusQuantity.GetValueOrDefault(),
                          OutBonusQuantity = StockInDetail.BonusReceived.GetValueOrDefault(),
                          UserData = StockInHeader.UserDesc,
                          EntryDate = Convert.ToDateTime(StockInHeader.EntryDate),
                          ExpireDate = StockInDetail.ExpireDate,
                          BatchNumber = StockInDetail.BatchNumber,
                          ActionDate = StockInHeader.ActionDate.GetValueOrDefault(),

                          ItemPackageId = itemPackage.BaseId,
                          ItemPackageName = package.NameArab
                      };

            return StockIn;
        }
        #endregion

        #region بتجيب  مرتجعات اذون الاستلام لصنف محدد ما بين فترة محددة سواء لفرع معين او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockInReturns(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var StockInReturn = from StockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                          .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0))
                                from StockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                                    .Where(x => x.StockInReturnHeaderId == StockInReturnHeader.BaseId && x.ItemId == ItemId)
                                join itemPackage in _itemPackageService.GetAll().AsQueryable() on StockInReturnDetail.ItemPackageId equals itemPackage.BaseId
                                join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                                from Item in _itemService.GetAll().AsQueryable()
                                    .Where(x => x.BaseId == StockInReturnDetail.ItemId && x.BaseId == ItemId)
                                join branch in _branchService.GetAll().AsQueryable() on StockInReturnHeader.BranchId equals branch
                                    .BaseId into branchList
                                from branch in branchList.DefaultIfEmpty()
                                select new ItemTransactionVM()
                                {
                                    BaseId = StockInReturnHeader.BaseId,
                                    TransactionType = "م استلام",
                                    TransactionTypeId = TransactionTypeData.StockInReturn,
                                    DocDate = StockInReturnHeader.DocDate,
                                    ItemId = StockInReturnDetail.ItemId,
                                    Remarks = StockInReturnHeader.Remarks,
                                    InQuantity = 0,
                                    OutQuantity = StockInReturnDetail.Quantity.GetValueOrDefault() +
                                                 StockInReturnDetail.BonusQuantity.GetValueOrDefault(),
                                    Balance = 0,
                                    SupplierClientId = StockInReturnHeader.SupplierId,
                                    SupplierClientName = _supplierService.GetAll().AsQueryable()
                                        .Where(y => y.BaseId == StockInReturnHeader.SupplierId).Select(y => y.Name_Arab)
                                        .FirstOrDefault(),
                                    BranchId = branch.BaseId,
                                    BranchName = branch.Name_Arab,
                                    UserData = StockInReturnHeader.UserDesc,
                                    EntryDate = Convert.ToDateTime(StockInReturnHeader.EntryDate),
                                    ExpireDate = StockInReturnDetail.ExpireDate,
                                    BatchNumber = StockInReturnDetail.BatchNumber,
                                    ActionDate = StockInReturnDetail.ActionDate.GetValueOrDefault(),

                                    ItemPackageId = itemPackage.BaseId,
                                    ItemPackageName = package.NameArab
                                };

            return StockInReturn;
        }
        #endregion

        #region بتجيب اذون الصرف من امر بيع لصنف محدد ما بين فترة محددة سواء لفرع محدد او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockOutsFromSellOrder(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var stockOuts = from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                           .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0) && x.TransferOrderId == null)
                            from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                                .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId && x.ItemId == ItemId)
                            join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockOutDetail.ItemPackageId equals itemPackage.BaseId
                            join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                            from Item in _itemService.GetAll().AsQueryable()
                                .Where(x => x.BaseId == stockOutDetail.ItemId && x.BaseId == ItemId)
                            join branch in _branchService.GetAll().AsQueryable() on stockOutHeader.BranchId equals branch.BaseId
                                into branchList
                            from branch in branchList.DefaultIfEmpty()
                            join toBranch in _branchService.GetAll().AsQueryable() on stockOutHeader.ToBranch equals toBranch.BaseId
                                into toBranchList
                            from toBranch in toBranchList.DefaultIfEmpty()
                            select new ItemTransactionVM()
                            {
                                BaseId = stockOutHeader.BaseId,
                                TransactionType = "صرف من أمر بيع",
                                TransactionTypeId = TransactionTypeData.StockOut,
                                DocDate = stockOutHeader.DocDate,
                                ItemId = stockOutDetail.ItemId,
                                Remarks = stockOutHeader.Notes,
                                InQuantity = 0,
                                OutQuantity = stockOutDetail.Quantity + stockOutDetail.BonusQuantity.GetValueOrDefault(),
                                SupplierClientId = stockOutHeader.ClientId > 0 ? stockOutHeader.ClientId : stockOutHeader.ToBranch,
                                SupplierClientName = stockOutHeader.ClientId > 0 ? _clientService.GetAll().AsQueryable()
                                   .Where(y => y.BaseId == stockOutHeader.ClientId).Select(y => y.NameArab).FirstOrDefault() : toBranch.Name_Arab,
                                BranchId = branch.BaseId,
                                BranchName = branch.Name_Arab,
                                UserData = stockOutHeader.UserDesc,
                                EntryDate = Convert.ToDateTime(stockOutHeader.EntryDate),
                                ExpireDate = stockOutDetail.ExpireDate,
                                BatchNumber = stockOutDetail.BatchNumber,
                                ActionDate = stockOutDetail.ActionDate.GetValueOrDefault(),

                                ItemPackageId = itemPackage.BaseId,
                                ItemPackageName = package.NameArab
                            };

            return stockOuts;

        }
        #endregion

        #region بتجيب اذون الصرف من طلب شراء لصنف محدد ما بين فترة محددة سواء لفرع محدد او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockOutsFromTransfer(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var stockOuts = from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                           .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0) && x.TransferOrderId != null)
                            from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                                .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId && x.ItemId == ItemId)
                            join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockOutDetail.ItemPackageId equals itemPackage.BaseId
                            join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                            from Item in _itemService.GetAll().AsQueryable()
                                .Where(x => x.BaseId == stockOutDetail.ItemId && x.BaseId == ItemId)
                            join branch in _branchService.GetAll().AsQueryable() on stockOutHeader.BranchId equals branch.BaseId
                                into branchList
                            from branch in branchList.DefaultIfEmpty()
                            join toBranch in _branchService.GetAll().AsQueryable() on stockOutHeader.ToBranch equals toBranch.BaseId
                                into toBranchList
                            from toBranch in toBranchList.DefaultIfEmpty()
                            select new ItemTransactionVM()
                            {
                                BaseId = stockOutHeader.BaseId,
                                TransactionType = "صرف من طلب شراء",
                                TransactionTypeId = TransactionTypeData.StockOut,
                                DocDate = stockOutHeader.DocDate,
                                ItemId = stockOutDetail.ItemId,
                                Remarks = stockOutHeader.Notes,
                                InQuantity = 0,
                                OutQuantity = stockOutDetail.Quantity + stockOutDetail.BonusQuantity.GetValueOrDefault(),
                                SupplierClientId = stockOutHeader.ClientId > 0 ? stockOutHeader.ClientId : stockOutHeader.ToBranch,
                                SupplierClientName = stockOutHeader.ClientId > 0 ? _clientService.GetAll().AsQueryable()
                                   .Where(y => y.BaseId == stockOutHeader.ClientId).Select(y => y.NameArab).FirstOrDefault() : toBranch.Name_Arab,
                                BranchId = branch.BaseId,
                                BranchName = branch.Name_Arab,
                                UserData = stockOutHeader.UserDesc,
                                EntryDate = Convert.ToDateTime(stockOutHeader.EntryDate),
                                ExpireDate = stockOutDetail.ExpireDate,
                                BatchNumber = stockOutDetail.BatchNumber,
                                ActionDate = stockOutDetail.ActionDate.GetValueOrDefault(),

                                ItemPackageId = itemPackage.BaseId,
                                ItemPackageName = package.NameArab
                            };

            return stockOuts;

        }
        public IQueryable<ItemTransactionVM> GetStockOutsFromTransferReceived(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var stockOuts = from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                           .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.ToBranch == branchId : x.BranchId > 0) && x.TransferOrderId != null)
                            from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                                .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId && x.ItemId == ItemId)
                            join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockOutDetail.ItemPackageId equals itemPackage.BaseId
                            join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                            from Item in _itemService.GetAll().AsQueryable()
                                .Where(x => x.BaseId == stockOutDetail.ItemId && x.BaseId == ItemId)
                            join branch in _branchService.GetAll().AsQueryable() on stockOutHeader.BranchId equals branch.BaseId
                                into branchList
                            from branch in branchList.DefaultIfEmpty()
                            join fromBranch in _branchService.GetAll().AsQueryable() on stockOutHeader.BranchId equals fromBranch.BaseId
                                into fromBranchList
                            from fromBranch in fromBranchList.DefaultIfEmpty()
                            select new ItemTransactionVM()
                            {
                                BaseId = stockOutHeader.BaseId,
                                TransactionType = "استلام من طلب شراء",
                                TransactionTypeId = TransactionTypeData.StockOut,
                                DocDate = stockOutHeader.DocDate,
                                ItemId = stockOutDetail.ItemId,
                                Remarks = stockOutHeader.Notes,
                                InQuantity = stockOutDetail.Quantity + stockOutDetail.BonusQuantity.GetValueOrDefault(),
                                OutQuantity = 0,
                                SupplierClientId = stockOutHeader.ClientId > 0 ? stockOutHeader.ClientId : stockOutHeader.ToBranch,
                                SupplierClientName = stockOutHeader.ClientId > 0 ? _clientService.GetAll().AsQueryable()
                                   .Where(y => y.BaseId == stockOutHeader.ClientId).Select(y => y.NameArab).FirstOrDefault() : fromBranch.Name_Arab,
                                BranchId = branch.BaseId,
                                BranchName = branch.Name_Arab,
                                UserData = stockOutHeader.UserDesc,
                                EntryDate = Convert.ToDateTime(stockOutHeader.EntryDate),
                                ExpireDate = stockOutDetail.ExpireDate,
                                BatchNumber = stockOutDetail.BatchNumber,
                                ActionDate = stockOutDetail.ActionDate.GetValueOrDefault(),

                                ItemPackageId = itemPackage.BaseId,
                                ItemPackageName = package.NameArab
                            };
            //        var stockOutHeaders = _stockOutHeaderService.GetAll()
            //.Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate
            //            && (branchId > 0 ? x.ToBranch == branchId : x.BranchId > 0)
            //            && x.TransferOrderId != null)
            //.ToList();
            //        var stockOutDetails = _stockOutDetailService.GetAll()
            //            .Where(x => stockOutHeaders.Select(h => h.BaseId).Contains(x.StockOutHeaderId) && x.ItemId == ItemId)
            //            .ToList();

            //        var itemPackages = _itemPackageService.GetAll().ToList();
            //        var packages = _packageService.GetAll().ToList();

            //        var branches = _branchService.GetAll().ToList();
            //        var fromBranches = _branchService.GetAll().ToList();
            //        var items = _itemService.GetAll().Where(x => x.BaseId == ItemId).ToList();
            //        var stockOuts = stockOutHeaders
            //            .Select(header => new
            //            {
            //                Header = header,
            //                Details = stockOutDetails.Where(detail => detail.StockOutHeaderId == header.BaseId).ToList()
            //            })
            //            .SelectMany(result => result.Details.Select(detail => new ItemTransactionVM
            //            {
            //                BaseId = result.Header.BaseId,
            //                TransactionType = "استلام من طلب شراء",
            //                DocDate = result.Header.DocDate,
            //                ItemId = detail.ItemId,
            //                // Add other mappings here...
            //            }))
            //            .ToList();


            return stockOuts;

        }
        #endregion

        #region بتجيب مرتجع اذون الصرف  لصنف محدد ما بين فترة محددة سواء لفرع محدد او لكل الفروع
        public IQueryable<ItemTransactionVM> GetStockOutReturn(DateTime StartDate, DateTime EndDate, int ItemId, int branchId)
        {
            var stockOutReturn = from stockOutReturnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable()
                           .Where(x => x.DocDate >= StartDate && x.DocDate <= EndDate && (branchId > 0 ? x.BranchId == branchId : x.BranchId > 0))
                                 from stockOutReturnDetail in _stockOutReturnDetailService.GetAll().AsQueryable()
                                     .Where(x => x.StockOutReturnHeaderId == stockOutReturnHeader.BaseId && x.ItemId == ItemId)
                                 join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockOutReturnDetail.ItemPackageId equals itemPackage.BaseId
                                 join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                                 from Item in _itemService.GetAll().AsQueryable()
                                     .Where(x => x.BaseId == stockOutReturnDetail.ItemId && x.BaseId == ItemId)
                                 join branch in _branchService.GetAll().AsQueryable() on stockOutReturnHeader.BranchId equals branch.BaseId
                                     into branchList
                                 from branch in branchList.DefaultIfEmpty()
                                 select new ItemTransactionVM()
                                 {
                                     BaseId = stockOutReturnHeader.BaseId,
                                     TransactionType = "م اذن توريد",
                                     TransactionTypeId = TransactionTypeData.StockOutReturn,
                                     DocDate = stockOutReturnHeader.DocDate,
                                     ItemId = stockOutReturnDetail.ItemId,
                                     Remarks = stockOutReturnHeader.Notes,
                                     InQuantity = stockOutReturnDetail.Quantity.GetValueOrDefault() + stockOutReturnDetail.BonusQuantity.GetValueOrDefault(),
                                     OutQuantity = 0,
                                     SupplierClientId = stockOutReturnHeader.ClientId,
                                     SupplierClientName = _clientService.GetAll().AsQueryable()
                                        .Where(y => y.BaseId == stockOutReturnHeader.ClientId).Select(y => y.NameArab).FirstOrDefault(),
                                     BranchId = branch.BaseId,
                                     BranchName = branch.Name_Arab,
                                     UserData = stockOutReturnHeader.UserDesc,
                                     EntryDate = Convert.ToDateTime(stockOutReturnHeader.EntryDate),
                                     ExpireDate = stockOutReturnDetail.ExpireDate,
                                     BatchNumber = stockOutReturnDetail.BatchNumber,
                                     ActionDate = stockOutReturnDetail.ActionDate.GetValueOrDefault(),

                                     ItemPackageId = itemPackage.BaseId,
                                     ItemPackageName = package.NameArab
                                 };

            return stockOutReturn;

        }
        #endregion

        public decimal GetItemOpenBalance(int ItemId, int branchId)
        {
            if (branchId == 0)
            {
                var OpenBalance = _itemOpenBalanceService.GetAll().AsQueryable().Where(x => x.ItemId == ItemId)
                    .Sum(x => x.BalanceQuantity);

                return OpenBalance;
            }
            else
            {
                var OpenBalance = _itemOpenBalanceService.GetAll().AsQueryable()
                    .Where(x => x.ItemId == ItemId && x.BranchId == branchId)
                    .Sum(x => x.BalanceQuantity);
                return OpenBalance;
            }
        }

        public IQueryable<ItemsTransactionsDto> GetItemsTransactions(DateTime fromDate, DateTime toDate)
        {
            var stockInData =
                  from stockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                      .Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                  from stockInDetail in _stockInDetailService.GetAll().AsQueryable()
                      .Where(x => x.StockInId == stockInHeader.BaseId).DefaultIfEmpty()
                  from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == stockInDetail.ItemId)
                  from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockInHeader.BranchId)
                  group new { item, stockInHeader, stockInDetail } by new { ItemId = stockInDetail.ItemId, ItemName = item.NameArab, BranchId = stockInHeader.BranchId, BranchName = branch.Name_Arab }
                 into g
                  select new ItemsTransactionsDto
                  {
                      ItemId = g.Key.ItemId,
                      ItemName = g.Key.ItemName,
                      BranchId = g.Key.BranchId,
                      BranchName = g.Key.BranchName,
                      StockInQuantity = g.Sum(x => x.stockInDetail.QuantityReceived.GetValueOrDefault()) + g.Sum(x => x.stockInDetail.BonusReceived.GetValueOrDefault())
                  };


            var stockInReturnData =
                from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                    .Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                from stockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockInReturnHeaderId == stockInReturnHeader.BaseId)
                    .DefaultIfEmpty()
                from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == stockInReturnDetail.ItemId)
                from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockInReturnHeader.BranchId)
                group new { item, stockInReturnHeader, stockInReturnDetail } by new { ItemId = stockInReturnDetail.ItemId, ItemName = item.NameArab, BranchId = stockInReturnHeader.BranchId, BranchName = branch.Name_Arab }
                into g
                select new ItemsTransactionsDto
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.ItemName,
                    BranchId = g.Key.BranchId,
                    BranchName = g.Key.BranchName,
                    StockInReturnQuantity = g.Sum(x => x.stockInReturnDetail.Quantity.GetValueOrDefault()) + g.Sum(x => x.stockInReturnDetail.BonusQuantity.GetValueOrDefault())
                };


            var stockOutData =
                from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                    .Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId).DefaultIfEmpty()
                from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutDetail.ItemId)
                from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutHeader.BranchId)
                group new { item, stockOutHeader, stockOutDetail } by new { ItemId = stockOutDetail.ItemId, ItemName = item.NameArab, BranchId = stockOutHeader.BranchId, BranchName = branch.Name_Arab }
                into g
                select new ItemsTransactionsDto
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.ItemName,
                    BranchId = g.Key.BranchId,
                    BranchName = g.Key.BranchName,
                    StockOutQuantity = g.Sum(x => x.stockOutDetail.Quantity) + g.Sum(x => x.stockOutDetail.BonusQuantity.GetValueOrDefault())
                };



            var stockOutReturnData =
                from stockOutReturnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable()
                    .Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                from stockOutReturnDetail in _stockOutReturnDetailService.GetAll().AsQueryable().Where(x => x.StockOutReturnHeaderId == stockOutReturnHeader.BaseId).DefaultIfEmpty()
                from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutReturnDetail.ItemId)
                from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutReturnHeader.BranchId)
                group new { item, stockOutReturnHeader, stockOutReturnDetail } by new { ItemId = stockOutReturnDetail.ItemId, ItemName = item.NameArab, BranchId = stockOutReturnHeader.BranchId, BranchName = branch.Name_Arab }
                into g
                select new ItemsTransactionsDto
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.ItemName,
                    BranchId = g.Key.BranchId,
                    BranchName = g.Key.BranchName,
                    StockOutReturnQuantity = g.Sum(x => x.stockOutReturnDetail.Quantity.GetValueOrDefault()) + g.Sum(x => x.stockOutReturnDetail.BonusQuantity.GetValueOrDefault())
                };


            var data =
                from item in _itemService.GetAll().AsQueryable()
                from branch in _branchService.GetAll().AsQueryable()
                from section in _sectionService.GetAll().AsQueryable().Where(x => x.BaseId == item.SectionId)
                from mainItem in _mainItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.MainItemId)
                from subItem in _subItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.SubItemId)
                from stockIn in stockInData.Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId).DefaultIfEmpty()
                from stockInReturn in stockInReturnData.Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId).DefaultIfEmpty()
                from stockOut in stockOutData.Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId).DefaultIfEmpty()
                from stockOutReturn in stockOutReturnData.Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId).DefaultIfEmpty()
                select new ItemsTransactionsDto
                {
                    ItemId = item.BaseId,
                    ItemName = item.NameArab,
                    SectionName = section.SectionName,
                    MainItemName = mainItem.MainItemName,
                    SubItemName = subItem.SubItemName,
                    BranchId = branch.BaseId,
                    BranchName = branch.Name_Arab,
                    StockInQuantity = stockIn.StockInQuantity,
                    StockInReturnQuantity = stockInReturn.StockInReturnQuantity,
                    StockOutQuantity = stockOut.StockOutQuantity,
                    StockOutReturnQuantity = stockOutReturn.StockOutReturnQuantity
                };
            return data.Where(x => x.StockInQuantity > 0 || x.StockInReturnQuantity > 0 || x.StockOutQuantity > 0 || x.StockOutReturnQuantity > 0);
        }

    

         public IQueryable<FastItemBalanceDto> GetItemsCurrentBalance()
        {
            // 1. إجمالي الوارد (StockIn + StockOutReturn)
            var totalStockIn =
                from stockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                from stockInDetail in _stockInDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockInId == stockInHeader.BaseId)
                group stockInDetail by new { stockInDetail.ItemId, stockInHeader.BranchId } into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    BranchId = g.Key.BranchId,
                    TotalIn = g.Sum(x => x.QuantityReceived.GetValueOrDefault() + x.BonusReceived.GetValueOrDefault())
                };

            var totalStockOutReturn =
                from stockOutReturnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable()
                from stockOutReturnDetail in _stockOutReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutReturnHeaderId == stockOutReturnHeader.BaseId)
                group stockOutReturnDetail by new { stockOutReturnDetail.ItemId, stockOutReturnHeader.BranchId } into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    BranchId = g.Key.BranchId,
                    TotalIn = g.Sum(x => x.Quantity.GetValueOrDefault() + x.BonusQuantity.GetValueOrDefault())
                };

            // 2. إجمالي الصادر (StockOut + StockInReturn)
            var totalStockOut =
                from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId)
                group stockOutDetail by new { stockOutDetail.ItemId, stockOutHeader.BranchId } into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    BranchId = g.Key.BranchId,
                    TotalOut = g.Sum(x => x.Quantity + x.BonusQuantity.GetValueOrDefault())
                };

            var totalStockInReturn =
                from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                from stockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.StockInReturnHeaderId == stockInReturnHeader.BaseId)
                group stockInReturnDetail by new { stockInReturnDetail.ItemId, stockInReturnHeader.BranchId } into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    BranchId = g.Key.BranchId,
                    TotalOut = g.Sum(x => x.Quantity.GetValueOrDefault() + x.BonusQuantity.GetValueOrDefault())
                };

            // 3. دمج البيانات والحصول على الرصيد
            var result =
                from item in _itemService.GetAll().AsQueryable()
                from branch in _branchService.GetAll().AsQueryable()
                from section in _sectionService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == item.SectionId).DefaultIfEmpty()
                from mainItem in _mainItemService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == item.MainItemId).DefaultIfEmpty()
                from subItem in _subItemService.GetAll().AsQueryable()
                    .Where(x => x.BaseId == item.SubItemId).DefaultIfEmpty()

                    // الوارد
                from stockIn in totalStockIn
                    .Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId)
                    .DefaultIfEmpty()
                from stockOutReturn in totalStockOutReturn
                    .Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId)
                    .DefaultIfEmpty()

                    // الصادر
                from stockOut in totalStockOut
                    .Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId)
                    .DefaultIfEmpty()
                from stockInReturn in totalStockInReturn
                    .Where(x => x.ItemId == item.BaseId && x.BranchId == branch.BaseId)
                    .DefaultIfEmpty()

                let totalIn = (stockIn.TotalIn) + (stockOutReturn.TotalIn)
                let totalOut = (stockOut.TotalOut) + (stockInReturn.TotalOut)
                let balance = totalIn - totalOut

                where balance != 0 // فقط الأصناف التي لها رصيد

                select new FastItemBalanceDto
                {
                    ItemId = item.BaseId,
                    ItemName = item.NameArab,
                    BranchId = branch.BaseId,
                    BranchName = branch.Name_Arab,
                    SectionName = section.SectionName,
                    MainItemName = mainItem.MainItemName,
                    SubItemName = subItem.SubItemName,
                    StockInTotal = totalIn,
                    StockOutTotal = totalOut,
                    CurrentBalance = balance
                };

            return result;
        }

        public decimal GetItemCurrentBalance(int ItemId, int branchId)
        {
            // 1. إجمالي الوارد (StockIn + StockOutReturn)
            var totalStockIn =
                (from stockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                 from stockInDetail in _stockInDetailService.GetAll().AsQueryable()
                     .Where(x => x.StockInId == stockInHeader.BaseId && x.ItemId == ItemId)
                 where branchId > 0 ? stockInHeader.BranchId == branchId : true
                 select stockInDetail.QuantityReceived.GetValueOrDefault() + stockInDetail.BonusReceived.GetValueOrDefault()).Sum();

            var totalStockOutReturn =
                (from stockOutReturnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable()
                 from stockOutReturnDetail in _stockOutReturnDetailService.GetAll().AsQueryable()
                     .Where(x => x.StockOutReturnHeaderId == stockOutReturnHeader.BaseId && x.ItemId == ItemId)
                 where branchId > 0 ? stockOutReturnHeader.BranchId == branchId : true
                 select stockOutReturnDetail.Quantity.GetValueOrDefault() + stockOutReturnDetail.BonusQuantity.GetValueOrDefault()).Sum();

            // 2. إجمالي الصادر (StockOut + StockInReturn)
            var totalStockOut =
                (from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                 from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable()
                     .Where(x => x.StockOutHeaderId == stockOutHeader.BaseId && x.ItemId == ItemId)
                 where branchId > 0 ? stockOutHeader.BranchId == branchId : true
                 select stockOutDetail.Quantity + stockOutDetail.BonusQuantity.GetValueOrDefault()).Sum();

            var totalStockInReturn =
                (from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                 from stockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable()
                     .Where(x => x.StockInReturnHeaderId == stockInReturnHeader.BaseId && x.ItemId == ItemId)
                 where branchId > 0 ? stockInReturnHeader.BranchId == branchId : true
                 select stockInReturnDetail.Quantity.GetValueOrDefault() + stockInReturnDetail.BonusQuantity.GetValueOrDefault()).Sum();

            var totalIn = totalStockIn + totalStockOutReturn;
            var totalOut = totalStockOut + totalStockInReturn;
            var currentBalance = totalIn - totalOut;

            return currentBalance;
        }

        public DateTime GetLastUpdated(int ItemId, int branchId)
        {
            throw new NotImplementedException();
        }

    }
}


    public class FastItemBalanceDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal StockInTotal { get; set; }
        public decimal StockOutTotal { get; set; }
    }
