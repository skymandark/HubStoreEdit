using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface IDistributionCycleService : IBaseService<DistributionCycle>
    {
        /// <summary>
        /// Get All Cycles for index Page
        /// </summary>
        /// <returns></returns>
        IQueryable<DistributionCycleDto> GetAllDistributionCycles();

        /// <summary>
        /// Get Required Model for Add or Edit View
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DistributionCycleDto GetDistributionModel(int id);

        /// <summary>
        /// Add or Edit Specific Cycle
        /// </summary>
        /// <param name="distributionCycleDto"></param>
        /// <param name="userName"></param>
        /// <param name="IpAddress"></param>
        /// <returns></returns>
        SuccessMessageDto Add_EditDistributionCycle(DistributionCycleDto distributionCycleDto,string userName,string IpAddress);

        /// <summary>
        /// Get All the EMployees of Type Driver
        /// </summary>
        /// <returns></returns>
        List<DriverDto> GetAllDrivers();

        /// <summary>
        /// Generate the table of cycles
        /// </summary>
        /// <param name="cycleModel"></param>
        /// <returns></returns>
        DistributionCycleDto GenerateCycles(DistributionCycleDto cycleModel);

        /// <summary>
        /// Delete the whole cycle
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        SuccessMessageDto DeleteCycle(int id);




    }
}
