using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IPharmaReplenishmentHeaderService : IBaseService<PharmaReplenishmentHeader>
    {
        /// <summary>
        /// Get All Replenishment Header Data
        /// </summary>
        /// <returns></returns>
        IQueryable<ReplenishmentHeaderVm> GetAllReplenishmentHeader();

        /// <summary>
        /// Get Replenishment Header By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ReplenishmentHeaderVm GetReplenishmentHeaderById(int id);

        /// <summary>
        /// Insert New Replenishment Header
        /// </summary>
        /// <param name="replenishment"></param>
        /// <param name="userName"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        SuccessMessageDto InsertReplenishmentHeader(ReplenishmentVm replenishment, string userName, string ipAddress);

        /// <summary>
        /// Update Replenishment Header
        /// </summary>
        /// <param name="replenishment"></param>
        /// <param name="userName"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        SuccessMessageDto UpdateReplenishmentHeader(ReplenishmentVm replenishment, string userName, string ipAddress);

        // تم عمل كومت بسبب عدم استخدامها

        //List<ReplenishmentResult> BuildPurchaseOrderFromReplenishment(ReplenishmentVm replenishment, string userName, string ipAddress);
        // تم عمل كومت بسبب عدم استخدامها

        //ReplenishmentResult SendPurchaseOrderFromReplenishment(ReplenishmentHeaderVm header ,List<ReplenishmentDetailVm> detail, string userName, string ipAddress);
        // تم عمل كومت بسبب عدم استخدامها

        //List<ReplenishmentDataVm> GetReplenishmentData(DateTime fromDate, DateTime toDate, int days, bool isDeficient);
    }
}
