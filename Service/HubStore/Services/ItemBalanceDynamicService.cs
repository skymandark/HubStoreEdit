//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using CoreOne.HubStore.Dtos;
//using CoreOne.HubStore.ViewModels;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using Repository;

//namespace Service.HubStore.Services
//{
//    public interface ItemBalanceDynamicService
//    {
//        Task<BalanceResponse> GetItemBalanceAsync(int itemId, int branchId);
//        Task<BalanceDto> CalculateBalanceAsync(int itemId, int branchId);
//        decimal GetItemActualBalance(int itemId, int branchId);
//        decimal GetItemAvailableBalance(int itemId, int branchId);

//        Task<Dictionary<int, decimal>> GetMultipleItemsBalanceAsync(int branchId, List<int> itemIds);
//    }

//    public class BalanceofDynamicService : ItemBalanceDynamicService
//    {

//        private ApplicationDbContext _context;
//        private readonly ILogger<BalanceofDynamicService> _logger;
//        public BalanceofDynamicService(ILogger<BalanceofDynamicService> logger, ApplicationDbContext context)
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

//            // 4. حساب الرصيد الحالي
//            var currentBalance = openingBalance + totalStockIn - totalStockOut;

//            return new BalanceDto
//            {
//                ItemId = itemId,
//                BranchId = branchId,
//                OpeningBalance = openingBalance,
//                TotalStockIn = totalStockIn,
//                TotalStockOut = totalStockOut,
//                CurrentBalance = currentBalance,
//                LastUpdated = DateTime.Now
//            };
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

//        public decimal GetItemActualBalance(int itemId, int branchId)
//        {
//            // حساب الرصيد الفعلي بشكل متزامن (يشمل المكافآت والمرتجعات)
//            var openingBalance = _context.ItemOpenBalances
//                .Where(x => x.ItemId == itemId && x.BranchId == branchId)
//                .Sum(x => (decimal?)x.OpenQuantity) ?? 0;

//            var totalStockIn = _context.StockInDetails
//                .Include(x => x.StockInHeader)
//                .Where(x => x.ItemId == itemId && x.StockInHeader.BranchId == branchId)
//                .Sum(x => (decimal?)(
//                    (decimal)(x.QuantityReceived ?? 0) + (decimal)(x.BonusReceived ?? 0)
//                )) ?? 0;

//            var totalStockInReturn = _context.StockInReturnDetails
//                .Include(x => x.StockInReturnHeader)
//                .Where(x => x.ItemId == itemId && x.StockInReturnHeader.BranchId == branchId)
//                .Sum(x => (decimal?)(
//                    (decimal)(x.Quantity ?? 0) + (decimal)(x.BonusQuantity ?? 0)
//                )) ?? 0;

//            var totalStockOut = _context.StockOutDetails
//                .Include(x => x.StockOutHeader)
//                .Where(x => x.ItemId == itemId && x.StockOutHeader.BranchId == branchId)
//                .Sum(x => (decimal?)(
//                    (decimal)(x.Quantity) + (decimal)(x.BonusQuantity ?? 0)
//                )) ?? 0;

//            var totalStockOutReturn = _context.StockOutReturnDetails
//                .Include(x => x.StockOutReturnHeader)
//                .Where(x => x.ItemId == itemId && x.StockOutReturnHeader.BranchId == branchId)
//                .Sum(x => (decimal?)(
//                    (decimal)(x.Quantity ?? 0) + (decimal)(x.BonusQuantity ?? 0)
//                )) ?? 0;

//            var actualBalance = openingBalance + totalStockIn + totalStockOutReturn - totalStockOut - totalStockInReturn;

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

//        public decimal GetItemCurrentBalance(int itemId, int branchId)
//        {
//            // 1️⃣ الرصيد الافتتاحي
//            var openingBalance = _context.ItemOpenBalances
//                .Where(x => x.ItemId == itemId &&
//                            (branchId == 0 || x.BranchId == branchId))
//                .Sum(x => (decimal?)x.OpenQuantity) ?? 0;

//            // 2️⃣ الوارد
//            var totalIn = _context.StockInDetails
//                .Where(x => x.ItemId == itemId &&
//                            (branchId == 0 || x.StockInHeader.BranchId == branchId))
//                .Sum(x => (decimal?)x.QuantityReceived) ?? 0;

//            // 3️⃣ المنصرف
//            var totalOut = _context.StockOutDetails
//                .Where(x => x.ItemId == itemId &&
//                            (branchId == 0 || x.StockOutHeader.BranchId == branchId))
//                .Sum(x => (decimal?)x.Quantity) ?? 0;

//            return openingBalance + totalIn - totalOut;
//        }

//    }
//    public class BalanceDto
//    {
//        public int ItemId { get; set; }
//        public int BranchId { get; set; }
//        public decimal OpeningBalance { get; set; }
//        public decimal TotalStockIn { get; set; }
//        public decimal TotalStockOut { get; set; }
//        public decimal CurrentBalance { get; set; }
//        public DateTime LastUpdated { get; set; }
//    }

//    public class BalanceResponse
//    {
//        public bool Success { get; set; }
//        public BalanceDto Data { get; set; }
//        public string Message { get; set; }
//    }
//}

