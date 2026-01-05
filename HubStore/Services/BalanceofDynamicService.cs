//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using CoreOne.HubStore.Contracts;
//using CoreOne.HubStore.Dtos;
//using CoreOne.HubStore.ViewModels;
//using HubStore.VM;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using Repository;

//namespace Service.HubStore.Services
//{
//    public class ItemBalanceDynamicService : ItemBalanceDynamicService
//    {

//        private ApplicationDbContext _context;
//        private readonly ILogger<ItemBalanceDynamicService> _logger;
//        public ItemBalanceDynamicService(ILogger<ItemBalanceDynamicService> logger, ApplicationDbContext context)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        public async Task<BalanceResponse> GetItemBalanceAsync(int itemId, int branchId)
//        {
//            try
//            {
//                var balanceDto = await CalculateBalanceAsync(itemId, branchId);

//                return new BalanceResponse
//                {
//                    Success = true,
//                    Data = balanceDto,
//                    Message = "Balance calculated successfully"
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error calculating balance for ItemId: {ItemId}, BranchId: {BranchId}",
//                    itemId, branchId);

//                return new BalanceResponse
//                {
//                    Success = false,
//                    Message = $"Error calculating balance: {ex.Message}"
//                };
//            }
//        }

//        public async Task<BalanceDto> CalculateBalanceAsync(int itemId, int branchId)
//        {
//            // 1. حساب رصيد الافتتاحي
//            var openingBalance = await _context.ItemOpenBalances
//                .Where(x => x.ItemId == itemId && x.BranchId == branchId)
//                .SumAsync(x => (decimal?)x.OpenQuantity) ?? 0;

//            // 2. حساب إجمالي الوارد
//            var totalStockIn = await _context.StockInDetails
//                .Include(x => x.StockInHeader)
//                .Where(x => x.ItemId == itemId &&
//                           x.StockInHeader.BranchId == branchId)
//                .SumAsync(x => (decimal?)(x.QuantityReceived ?? 0)) ?? 0;

//            // 3. حساب إجمالي الصادر
//            var totalStockOut = await _context.StockOutDetails
//                .Include(x => x.StockOutHeader)
//                .Where(x => x.ItemId == itemId &&
//                           x.StockOutHeader.BranchId == branchId)
//                .SumAsync(x => (decimal?)x.Quantity) ?? 0;

//            // 4. حساب الرصيد الحالي (الفعلي)
//            var actualBalance = openingBalance + totalStockIn - totalStockOut;

//            return new BalanceDto
//            {
//                ItemId = itemId,
//                BranchId = branchId,
//                OpeningBalance = openingBalance,
//                TotalStockIn = totalStockIn,
//                TotalStockOut = totalStockOut,
//                CurrentBalance = actualBalance,
//                LastUpdated = DateTime.Now
//            };
//        }
//        [HttpGet("actual-balance")]
//        public decimal GetItemActualBalance(int itemId, int branchId)
//        {
//            // حساب الرصيد الفعلي بشكل متزامن
//            var openingBalance = _context.ItemOpenBalances
//                .Where(x => x.ItemId == itemId && x.BranchId == branchId)
//                .Sum(x => (decimal?)x.OpenQuantity) ?? 0;

//            var totalStockIn = _context.StockInDetails
//                .Include(x => x.StockInHeader)
//                .Where(x => x.ItemId == itemId &&
//                           x.StockInHeader.BranchId == branchId)
//                .Sum(x => (decimal?)(x.QuantityReceived ?? 0)) ?? 0;

//            var totalStockOut = _context.StockOutDetails
//                .Include(x => x.StockOutHeader)
//                .Where(x => x.ItemId == itemId &&
//                           x.StockOutHeader.BranchId == branchId)
//                .Sum(x => (decimal?)x.Quantity) ?? 0;

//            var actualBalance = openingBalance + totalStockIn - totalStockOut;

//            return actualBalance;
//        }

//        public decimal GetItemAvailableBalance(int itemId, int branchId)
//        {
//            var actualBalance = GetItemActualBalance(itemId, branchId);
//            var reservedQuantity = CalculateReservedQuantity(itemId, branchId);
//            return actualBalance - reservedQuantity;
//        }

//        private decimal CalculateReservedQuantity(int itemId, int branchId)
//        {
//            decimal reserved = 0;

//            // طلبات التحويل المعلقة من هذا الفرع
//            var pendingRequests = _context.Requests
//                .Where(r => r.RequestDefId == 23 && r.Status == 55) // Pending transfer header
//                .ToList();

//            foreach (var headerReq in pendingRequests)
//            {
//                var header = JsonConvert.DeserializeObject<RequestTransferOrderHeaderDto>(headerReq.RequestContent);
//                if (header.FromBranchId == branchId)
//                {
//                    var detailReqs = _context.Requests
//                        .Where(r => r.RequestDefId == 24 && r.RequestId == headerReq.RequestId)
//                        .ToList();

//                    foreach (var detailReq in detailReqs)
//                    {
//                        var detail = JsonConvert.DeserializeObject<TransferOrderDetailsDto>(detailReq.RequestContent);
//                        if (detail.ItemId == itemId)
//                        {
//                            reserved += detail.Quantity;
//                        }
//                    }
//                }
//            }

//            return reserved;
//        }

//        private async Task<decimal> CalculateReservedQuantityAsync(int itemId, int branchId)
//        {
//            decimal reserved = 0;

//            // طلبات التحويل المعلقة من هذا الفرع
//            var pendingRequests = await _context.Requests
//                .Where(r => r.RequestDefId == 23 && r.Status == 55) // Pending transfer header
//                .ToListAsync();

//            foreach (var headerReq in pendingRequests)
//            {
//                var header = JsonConvert.DeserializeObject<RequestTransferOrderHeaderDto>(headerReq.RequestContent);
//                if (header.FromBranchId == branchId)
//                {
//                    var detailReqs = await _context.Requests
//                        .Where(r => r.RequestDefId == 24 && r.RequestId == headerReq.RequestId)
//                        .ToListAsync();

//                    foreach (var detailReq in detailReqs)
//                    {
//                        var detail = JsonConvert.DeserializeObject<TransferOrderDetailsDto>(detailReq.RequestContent);
//                        if (detail.ItemId == itemId)
//                        {
//                            reserved += detail.Quantity;
//                        }
//                    }
//                }
//            }

//            // يمكن إضافة طلبات البيع المعلقة وغيرها هنا
//            // مثال: pending sell orders, etc.

//            return reserved;
//        }

//        public async Task<List<ItemBalanceVm>> GetAllItemsBalancesAsync(int branchId)
//        {
//            var result = new List<ItemBalanceVm>();

//            // الحصول على جميع الأصناف المتاحة مع أسمائها
//            var allItems = await _context.Items
//                .Select(x => new { x.BaseId, x.NameArab })
//                .ToListAsync();

//            var branch = await _context.Branches
//                .Where(b => b.BaseId == branchId)
//                .Select(b => b.Name_Arab)
//                .FirstOrDefaultAsync();

//            foreach (var item in allItems)
//            {
//                var balanceDto = await CalculateBalanceAsync(item.BaseId, branchId);
//                var reserved = await CalculateReservedQuantityAsync(item.BaseId, branchId);
//                var actualBalance = balanceDto.CurrentBalance;
//                var availableBalance = actualBalance - reserved;

//                result.Add(new ItemBalanceVm
//                {
//                    ItemId = item.BaseId,
//                    ItemName = item.NameArab,
//                    BranchId = branchId,
//                    BranchName = branch,
//                    ActualBalance = actualBalance,
//                    AvailableBalance = availableBalance,
//                    OpeningBalance = balanceDto.OpeningBalance,
//                    TotalStockIn = balanceDto.TotalStockIn,
//                    TotalStockOut = balanceDto.TotalStockOut,
//                    LastUpdated = DateTime.Now
//                });
//            }

//            return result;
//        }

//        public async Task<Dictionary<int, decimal>> GetMultipleItemsBalanceAsync(int branchId, List<int> itemIds)
//        {
//            var result = new Dictionary<int, decimal>();

//            foreach (var itemId in itemIds)
//            {
//                var balance = await CalculateBalanceAsync(itemId, branchId);
//                result[itemId] = balance.CurrentBalance;
//            }

//            return result;
//        }

//        public async Task<string> GetActualBalancesJsonAsync(int branchId)
//        {
//            var balances = await GetAllItemsBalancesAsync(branchId);
//            return JsonConvert.SerializeObject(balances);
//        }

//    }

//}

