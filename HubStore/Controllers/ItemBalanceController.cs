//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using CoreOne.HubStore.Contracts;
//using HubStore.VM;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Service.HubStore.Services;

//namespace HubStore.Controllers
//{
//    [Authorize]
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ItemBalanceController : ControllerBase
//    {
//        private readonly BalanceofDynamicService _balanceService;
//        private readonly IItemBalanceService _itemBalanceService;

//        public ItemBalanceController(BalanceofDynamicService balanceService, IItemBalanceService itemBalanceService)
//        {
//            _balanceService = balanceService;
//            _itemBalanceService = itemBalanceService;
//        }

//        [HttpGet("actual-balances")]
//        public async Task<IActionResult> GetActualBalances(int branchId)
//        {
//            try
//            {
//                var json = await _balanceService.GetActualBalancesJsonAsync(branchId);
//                return Content(json, "application/json");
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//        }

//        [HttpGet("item-balance")]
//        public IActionResult GetItemBalance(int itemId, int branchId)
//        {
//            try
//            {
//                var openingBalance = _itemBalanceService.GetItemOpenBalance(itemId, branchId);
//                var currentBalance = _itemBalanceService.GetItemCurrentBalance(itemId, branchId);
//                var lastUpdated = _itemBalanceService.GetLastUpdated(itemId, branchId);

//                var result = new
//                {
//                    ItemId = itemId,
//                    BranchId = branchId,
//                    OpeningBalance = openingBalance,
//                    CurrentBalance = currentBalance,
//                    LastUpdated = lastUpdated
//                };

//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//        }

//        [HttpGet("all-item-balances")]
//        public IActionResult GetAllItemBalances(int branchId)
//        {
//            try
//            {
//                var balances = _itemBalanceService.GetAllItemBalances(branchId);
//                return Ok(balances);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//        }

//    }
//}