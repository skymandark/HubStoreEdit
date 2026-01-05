using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Dtos;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemCurrentBalanceService : IBaseService<ItemCurrentBalance>
    {
        /// <summary>
        /// Get Current Balance By Item Id
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        //IQueryable<ItemCurrentBalanceVm> GetCurrentBalanceByItemId(int itemId);

        IQueryable<ItemOpenBalanceStockReport> GetitemCurrentBalancesForStockReport(int[] BranchesList, bool IsGrouped,int vendorId);
        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //IQueryable<DeficiencyReportDto> DeficiencyCurrentBalance(int? MaxType, DateTime? FilterExpireDate, int branchId,int vendorId);
        IEnumerable<ItemOpenBalanceVm> GetItemOpenBalanceForStockOut(int itemId, int requestId,int BranchId , int itemPackageId);
        /// <summary>
        /// GetBalanceAfterAllDeduction
        /// </summary>
        /// <param name="balance"></param>
        /// <returns>BalanceAfterDeductionDto</returns>
        /// // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //BalanceAfterDeductionDto GetBalanceAfterDeduction(BalanceAfterDeductionDto balance);

        public List<NewItemBalanceVM> UpdateItemBalance(List<NewItemBalanceVM> item, int requestDefId);

        /// <summary>
        ///
        /// </summary>
        /// <param name="BranchesList"></param>
        /// <returns></returns>
        public IQueryable<StockCostReportDto> GetStockCostBalances(int[] BranchesList);

        void UpdateItemCostIfZeroBalance();

        SuccessMessageDto UpdatePricesInCurrentBalance(List<SendItemPriceHistory> data, string userName, string ipAddress);

        int GetBalanceForItem(int itemId, int itemPackageId , int branchId , decimal priceS);

        public void DeductFromBalance(NewItemBalanceVM bal);
        public void DeductAndTransferFromBalance(NewTranferedItemBalanceVM bal);
        public void TransferItemBalance(NewItemBalanceVM2 bal);
        public void HandleItemCost(NewItemBalanceVM2 bal);
    }
}
