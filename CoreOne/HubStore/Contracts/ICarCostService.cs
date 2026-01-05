using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface ICarCostService : IBaseService<CarCost>
    {
        /// <summary>
        /// Get Every Car Cost Details for Index Page
        /// </summary>
        /// <returns></returns>
        IQueryable<CarCostDto> GetAllCarsCosts();

        /// <summary>
        /// Get car Cost Model for Add or Edit
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        CarCostDto GetCarCostModel(int id);

        /// <summary>
        /// Add or Edit CarCost
        /// </summary>
        /// <param name="carCostDto"></param>
        /// <param name="userName"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        SuccessMessageDto Add_EditCarCost(CarCostDto carCostDto,string userName,string ipAddress);

        /// <summary>
        /// Delete speciifc Car Cost
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        SuccessMessageDto DeleteCarCost(int id);




    }
}
