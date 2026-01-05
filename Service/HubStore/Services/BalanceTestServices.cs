using System;
using System.Collections.Generic;
using System.Text;

using System.Linq;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
namespace Service.HubStore.Services
{
    public interface BalanceTestServices
    {

        int GetActualBalance(int itemId, int branchId);


        // Available balance (after subtracting pending transfer orders for the branch)
        int GetAvailableBalance(int itemId, int branchId);


        // Bulk helper: available balances for many items in a branch
        IDictionary<int, int> GetAvailableBalancesForBranch(int branchId, IEnumerable<int> itemIds);
    }

    public class BalanceTest : BalanceTestServices
    {
        private readonly IItemCurrentBalanceService _itemCurrentBalanceService;
        private readonly ITransferOrderHeaderService _transferOrderHeaderService;
        private readonly IRepository<TransferOrderDetail> _transferOrderDetailRepository;

        public BalanceTest(
            IItemCurrentBalanceService itemCurrentBalanceService,
            ITransferOrderHeaderService transferOrderHeaderService,
            IRepository<TransferOrderDetail> transferOrderDetailRepository
            )
        {
            _itemCurrentBalanceService = itemCurrentBalanceService;
            _transferOrderHeaderService = transferOrderHeaderService;
            _transferOrderDetailRepository = transferOrderDetailRepository;
        }

        public int GetActualBalance(int itemId, int branchId)
        {
            var query = _itemCurrentBalanceService.GetAll()
            .Where(x => x.ItemId == itemId && x.BranchId == branchId && x.BalanceQuantity > 0);


            return query.Select(x => x.BalanceQuantity).DefaultIfEmpty(0).Sum();
        }

        public int GetAvailableBalance(int itemId, int branchId)
        {
            var actual = GetActualBalance(itemId, branchId);


            // pending transfer quantities for this item from this branch
            var pending = (from header in _transferOrderHeaderService.GetAll().AsQueryable().Where(h => h.TransferOrderStatusId == 0 && h.FromBranchId == branchId)
                           join detail in _transferOrderDetailRepository.GetAll().AsQueryable().Where(d => d.ItemId == itemId) on header.BaseId equals detail.TransferOrderId
                           select (detail.Quantity - detail.OutQuantity)).DefaultIfEmpty(0).Sum();


            var available = actual - pending;
            return (int)Math.Max(0, available);
        }

        public IDictionary<int, int> GetAvailableBalancesForBranch(int branchId, IEnumerable<int> itemIds)
        {
            var ids = itemIds.Distinct().ToList();


            // actual balances grouped
            var actuals = _itemCurrentBalanceService.GetAll()
            .Where(x => x.BranchId == branchId && ids.Contains(x.ItemId) && x.BalanceQuantity > 0)
            .GroupBy(x => x.ItemId)
            .Select(g => new { ItemId = g.Key, Balance = g.Sum(p => p.BalanceQuantity) })
            .ToDictionary(x => x.ItemId, x => x.Balance);


            // pending transfers grouped
            var pendingDetails = from header in _transferOrderHeaderService.GetAll().AsQueryable().Where(h => h.TransferOrderStatusId == 0 && h.FromBranchId == branchId)
                                 join detail in _transferOrderDetailRepository.GetAll().AsQueryable().Where(d => ids.Contains(d.ItemId)) on header.BaseId equals detail.TransferOrderId
                                 group detail by detail.ItemId into g
                                 select new { ItemId = g.Key, Pending = g.Sum(d => d.Quantity - d.OutQuantity) };


            var pendingsDict = pendingDetails.ToDictionary(x => x.ItemId, x => x.Pending);


            var result = new Dictionary<int, int>();


            foreach (var id in ids)
            {
                var actual = actuals.ContainsKey(id) ? actuals[id] : 0;
                var pending = pendingsDict.ContainsKey(id) ? pendingsDict[id] : 0;
                var available = Math.Max(0, actual - pending);
                result[id] = (int)available;
            }


            return result;
        }
    }
}
