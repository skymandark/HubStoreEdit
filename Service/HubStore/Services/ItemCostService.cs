using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using static Newtonsoft.Json.JsonConvert;
namespace Service.HubStore.Services
{
    public class ItemCostService : BaseService<ItemCost>, IItemCostService
    {
        private readonly ILogService _logService;
        private readonly IItemPackageService _itemPackageService;
        public ItemCostService(IRepository<ItemCost> repository, ILogService logService, IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _logService = logService;
            _repository = repository;
        }


        //ToGetItemCostFormAnyStockIn
        public decimal GetItemCostValueIn(ItemBalanceDto balance)
        {
            var cost = _repository.GetAll().AsQueryable().Where(x => x.ItemId == balance.ItemId)
                .Select(s => s.CostValue)
                .FirstOrDefault();
            if ((balance.Quantity + balance.StockQuantity) != 0)
            {
                return Math.Round(
                    ((balance.StockQuantity * cost) + (balance.Quantity * balance.Price)) /
                    (balance.Quantity + balance.StockQuantity), 2, MidpointRounding.AwayFromZero);
            }

            return 0;
        }

    

        //ToGetItemCostFormAnyStockOut
        public decimal GetItemCostValueOut(ItemBalanceDto balance)
        {
            var cost = _repository.GetAll().AsQueryable().Where(x => x.ItemId == balance.ItemId)
                .Select(s => s.CostValue)
                .FirstOrDefault();

            if ((balance.StockQuantity - balance.Quantity) != 0)
            {
                return Math.Round(
                    ((balance.StockQuantity * cost) - (balance.Quantity * balance.Price)) /
                    (balance.StockQuantity - balance.Quantity), 2, MidpointRounding.AwayFromZero);
            }

            return 0;
        }

     

        public List<ItemCurrentBalance> UpdateCost(List<NewItemBalanceVM> item, int requestDefId)
        {
            // if (RequestDefId == 3) // StockIn
            // if (RequestDefId == 21) // StockInReturn
            // if (RequestDefId == 13) // StockOutReturn

            // if (requestDefId == 3)
            // {

            foreach (var itm in item.Select(x => new { x.ItemId, x.ItemPackageId }).Distinct())
            {
                // string UserId = HttpContext.Session.GetString("UserId");
                // string UserName = HttpContext.Session.GetString("UserName");
                // string IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                // string userDesc =     String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");

                int bId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostBaseId.GetValueOrDefault())
                    .FirstOrDefault();
                decimal cost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostPrice).FirstOrDefault();
                if (bId == 0)
                {
                    decimal newCost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity * x.Price).Sum();
                    decimal inBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity).Sum();

                    var currentItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == itm.ItemPackageId).FirstOrDefault().LevelId;

                    if (currentItemPackageLevel > 1)
                    {
                        var list = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == itm.ItemId && n.LevelId < currentItemPackageLevel);
                        var numberOfUnitInLevel1 = list.ToList().Aggregate(1, (x, y) => x * y.PackageCount);
                        var quntityInOfLevel1 = inBal / numberOfUnitInLevel1;
                        //var costVal = newCost / quntityInOfLevel1;
                        var costVal = (requestDefId == 3 || requestDefId == 13 || requestDefId == 25) ? (newCost / quntityInOfLevel1) : (newCost / quntityInOfLevel1) * -1;

                        ItemCost itemCost = new ItemCost()
                        {
                            BaseId = _repository.GetMaxId(),
                            BranchId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.BranchId).FirstOrDefault(),
                            ItemId = itm.ItemId,
                            CostValue = costVal,
                            ActionDate = DateTime.Now,
                            ActionType = "I"

                        };
                        _repository.Insert(itemCost);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCosts, null, SerializeObject(itemCost));
                    }
                    else
                    {
                        ItemCost itemCost = new ItemCost()
                        {
                            BaseId = _repository.GetMaxId(),
                            BranchId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.BranchId).FirstOrDefault(),
                            ItemId = itm.ItemId,
                            CostValue = (requestDefId == 3 || requestDefId == 13 || requestDefId == 25) ? (newCost / inBal) : (newCost / inBal) * -1,
                            ActionDate = DateTime.Now,
                            ActionType = "I"

                        };
                        _repository.Insert(itemCost);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCosts, null, SerializeObject(itemCost));
                    }
                }
                else
                {
                    decimal newCost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity * x.Price).Sum();
                    decimal inBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity).Sum();

                    var currentItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == itm.ItemPackageId).FirstOrDefault().LevelId;

                    var list = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == itm.ItemId && n.LevelId < currentItemPackageLevel);
                    var numberOfUnitInLevel1 = list.ToList().Aggregate(1, (x, y) => x * y.PackageCount);

                    var quntityInOfLevel1 = inBal / numberOfUnitInLevel1;
                    decimal currBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.TotalCurrentBalance)
                        .FirstOrDefault();
                    decimal costValue = 0;

                    if (requestDefId == 3 || requestDefId == 13 || requestDefId == 25)
                    {
                        costValue = ((cost * currBal) + newCost) / (currBal + quntityInOfLevel1);
                    }
                    else
                    {
                        costValue = (currBal - inBal) == 0 ? 0 : ((cost * currBal) - newCost) / (currBal - quntityInOfLevel1);
                    }

                    var baseId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostBaseId.GetValueOrDefault())
.FirstOrDefault();
                    var oldItemCost = SerializeObject(_repository.Get(baseId));
                    var itemCostInDb = _repository.Get(baseId);
                    if (itemCostInDb != null)
                    {
                        itemCostInDb.BranchId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.BranchId).FirstOrDefault();
                        itemCostInDb.ItemId = itm.ItemId;
                        itemCostInDb.CostValue = costValue;
                        itemCostInDb.ActionDate = DateTime.Now;
                        itemCostInDb.ActionType = "U";

                        _repository.Update(itemCostInDb);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCosts, oldItemCost, SerializeObject(itemCostInDb));
                    }
                }
                // }
            }

            return new List<ItemCurrentBalance>();
        }
        public List<ItemCurrentBalance> UpdateCostOneLevel(List<NewItemBalanceVM> items, int requestDefId)
        {
            // Group items by ItemId to reduce repetitive queries
            var groupedItems = items.GroupBy(x => x.ItemId);

            foreach (var group in groupedItems)
            {
                var itm = group.Key;
                var relevantItems = group.ToList();

                int bId = relevantItems.Select(x => x.CostBaseId.GetValueOrDefault()).FirstOrDefault();
                decimal cost = relevantItems.Select(x => x.ConsumerPrice).FirstOrDefault();
                decimal newCost = relevantItems.Sum(x => x.Quantity * x.ConsumerPrice);
                decimal inBal = relevantItems.Sum(x => x.Quantity);
                int branchId = relevantItems.Select(x => x.BranchId).FirstOrDefault();

                if (bId == 0)
                {
                    decimal costValue = 0;
                    if (inBal != 0)
                    {
                        decimal divisionResult = newCost / inBal;
                        costValue = (requestDefId == 3 || requestDefId == 13 || requestDefId == 25)
                            ? divisionResult
                            : divisionResult * -1;
                    }
                    else
                    {
                        // Handle zero denominator case
                        // You can decide to set costValue to 0 or handle it differently
                        costValue = 0;
                        // Optionally, log this occurrence for further analysis
                        _logService.AddLog(LogData.ItemCosts, null, $"Division by zero for ItemId: {itm}");
                    }

                    ItemCost newItemCost = new ItemCost
                    {
                        BaseId = _repository.GetMaxId(),
                        BranchId = branchId,
                        ItemId = itm,
                        CostValue = costValue,
                        ActionDate = DateTime.Now,
                        ActionType = "I"
                    };

                    _repository.Insert(newItemCost);
                    _repository.SaveChanges();
                    _logService.AddLog(LogData.ItemCosts, null, SerializeObject(newItemCost));
                }
                else
                {
                    decimal currBal = relevantItems.Select(x => x.TotalCurrentBalance).FirstOrDefault();
                    decimal costValue = 0;

                    if (requestDefId == 3 || requestDefId == 13 || requestDefId == 25)
                    {
                        if (currBal + inBal != 0)
                        {
                            costValue = ((cost * currBal) + newCost) / (currBal + inBal);
                        }
                        else
                        {
                            costValue = 0;
                            _logService.AddLog(LogData.ItemCosts, null, $"Division by zero for ItemId: {itm} with currBal + inBal = 0");
                        }
                    }
                    else
                    {
                        if (currBal - inBal != 0)
                        {
                            costValue = ((cost * currBal) - newCost) / (currBal - inBal);
                        }
                        else
                        {
                            costValue = 0;
                            _logService.AddLog(LogData.ItemCosts, null, $"Division by zero for ItemId: {itm} with currBal - inBal = 0");
                        }
                    }

                    var itemCostInDb = _repository.Get(bId);
                    if (itemCostInDb != null)
                    {
                        var oldItemCost = SerializeObject(itemCostInDb);

                        itemCostInDb.BranchId = branchId;
                        itemCostInDb.ItemId = itm;
                        itemCostInDb.CostValue = costValue;
                        itemCostInDb.ActionDate = DateTime.Now;
                        itemCostInDb.ActionType = "U";

                        _repository.Update(itemCostInDb);
                        _repository.SaveChanges();
                        _logService.AddLog(LogData.ItemCosts, oldItemCost, SerializeObject(itemCostInDb));
                    }
                }
            }

            return new List<ItemCurrentBalance>();
        }



        //original one
        //public List<ItemCurrentBalance> UpdateCost(List<NewItemBalanceVM> item, int requestDefId)
        //{
        //    // if (RequestDefId == 3) // StockIn
        //    // if (RequestDefId == 21) // StockInReturn
        //    // if (RequestDefId == 13) // StockOutReturn

        //    // if (requestDefId == 3)
        //    // {

        //    foreach ( var itm in item.Select(x => new { x.ItemId , x.ItemPackageId } ).Distinct())
        //    {
        //        // string UserId = HttpContext.Session.GetString("UserId");
        //        // string UserName = HttpContext.Session.GetString("UserName");
        //        // string IPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
        //        // string userDesc =     String.Concat("User=", UserName, ";", "IPAddress=", IPAddress, ";");

        //        int bId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostBaseId.GetValueOrDefault())
        //            .FirstOrDefault();
        //        decimal cost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostPrice).FirstOrDefault();
        //        if (bId == 0)
        //        {
        //            decimal newCost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity * x.Price).Sum();
        //            decimal inBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity).Sum();
        //            ItemCost itemCost = new ItemCost()
        //            {
        //                BaseId = _repository.GetMaxId(),
        //                BranchId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.BranchId).FirstOrDefault(),
        //                ItemId = itm.ItemId,
        //                ItemPackageId = itm.ItemPackageId,
        //                CostValue = (requestDefId == 3 || requestDefId == 13) ? (newCost / inBal) : (newCost / inBal) * -1,
        //                ActionDate = DateTime.Now,
        //                ActionType = "I"

        //            };
        //            _repository.Insert(itemCost);
        //            _repository.SaveChanges();
        //            _logService.AddLog(LogData.ItemCosts, null, SerializeObject(itemCost));
        //        }
        //        else
        //        {
        //            decimal newCost = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity * x.Price).Sum();
        //            decimal inBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.Quantity).Sum();
        //            decimal currBal = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.TotalCurrentBalance)
        //                .FirstOrDefault();
        //            decimal costValue = 0;
        //            if (requestDefId == 3 || requestDefId == 13)
        //            {
        //                costValue = ((cost * currBal) + newCost) / (currBal + inBal);
        //            }
        //            else
        //            {
        //                costValue = (currBal - inBal) == 0 ? 0 : ((cost * currBal) - newCost) / (currBal - inBal);
        //            }

        //            var baseId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.CostBaseId.GetValueOrDefault())
        //                .FirstOrDefault();
        //            var oldItemCost = SerializeObject(_repository.Get(baseId));
        //            var itemCostInDb = _repository.Get(baseId);
        //            if (itemCostInDb != null)
        //            {
        //                itemCostInDb.BranchId = item.Where(x => x.ItemId == itm.ItemId && x.ItemPackageId == itm.ItemPackageId).Select(x => x.BranchId).FirstOrDefault();
        //                itemCostInDb.ItemId = itm.ItemId;
        //                itemCostInDb.ItemPackageId = itm.ItemPackageId;
        //                itemCostInDb.CostValue = costValue;
        //                itemCostInDb.ActionDate = DateTime.Now;
        //                itemCostInDb.ActionType = "U";

        //                _repository.Update(itemCostInDb);
        //                _repository.SaveChanges();
        //                _logService.AddLog(LogData.ItemCosts, oldItemCost, SerializeObject(itemCostInDb));
        //            }

        //        }
        //        // }
        //    }

        //    return new List<ItemCurrentBalance>();
        //}

        //public void UpdateCost2(NewItemBalanceVM bal)
        //{
        //    var selectedItemPackageLevel = _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == bal.ItemPackageId).FirstOrDefault().LevelId;
        //    var quantityOfLowestUnit = _itemPackageService.GetAll().AsQueryable().Where(n => n.LevelId >= selectedItemPackageLevel && n.ItemId == bal.ItemId).ToList().Aggregate(1,(x, y) => (x * y.PackageCount));

        //    decimal lowestUnitCostPrice = bal.Price / quantityOfLowestUnit;

        //    var list = _itemPackageService.GetAll().AsQueryable().Where(n => n.ItemId == bal.ItemId).ToList();
        //    foreach (var itemPack in list)
        //    {
        //        var itemCostInDb = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemPack.ItemId && n.ItemPackageId == itemPack.BaseId && n.BranchId == bal.BranchId).FirstOrDefault();

        //        if (itemCostInDb != null)
        //        {
        //            var oldItemCost = SerializeObject(itemCostInDb);

        //            itemCostInDb.CostValue = list.Where(n => n.LevelId >= itemPack.LevelId).Aggregate(1, (x, y) => (x * y.PackageCount)) * lowestUnitCostPrice;
        //            itemCostInDb.ActionDate = DateTime.Now;
        //            itemCostInDb.ActionType = "U";

        //            _repository.Update(itemCostInDb);
        //            _repository.SaveChanges();
        //            _logService.AddLog(LogData.ItemCosts, oldItemCost, SerializeObject(itemCostInDb));
        //        }
        //        else
        //        {
        //            ItemCost itemCost = new ItemCost()
        //            {
        //                BaseId = _repository.GetMaxId(),
        //                BranchId = bal.BranchId,
        //                ItemId = bal.ItemId,
        //                ItemPackageId = itemPack.BaseId,
        //                CostValue = list.Where(n => n.LevelId >= itemPack.LevelId).Aggregate(1, (x, y) => (x * y.PackageCount)) * lowestUnitCostPrice,
        //                ActionDate = DateTime.Now,
        //                ActionType = "I"

        //            };
        //            _repository.Insert(itemCost);
        //            _repository.SaveChanges();
        //            _logService.AddLog(LogData.ItemCosts, null, SerializeObject(itemCost));
        //        }
        //    }
        //}


    }
}