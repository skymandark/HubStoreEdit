using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ShipmentTypeService : BaseService<ShipmentType> , IShipmentTypeService
    {
        public ShipmentTypeService(IRepository<ShipmentType> repository) : base(repository)
        {

        }
    }
}
