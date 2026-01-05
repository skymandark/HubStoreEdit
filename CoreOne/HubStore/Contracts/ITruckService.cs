using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ITruckService : IBaseService<Truck>
    {
        /// <summary>
        /// Get All Trucks for Index Page
        /// </summary>
        /// <returns></returns>
        IQueryable<TruckVm> GetAllTrucks();


        /// <summary>
        /// Delete Specific Truck
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        SuccessMessageDto DeleteTruck(int id);


        /// <summary>
        /// Get Model for Add or Edit
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        TruckVm GetTruckModel(int id);

        /// <summary>
        /// Add or Edit Truck
        /// </summary>
        /// <param name="truckVm"></param>
        /// <param name="userName"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        SuccessMessageDto Add_EditTruck(TruckVm truckVm, string userName, string ipAddress);
    }
}
