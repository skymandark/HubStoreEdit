using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class CarCostDefService : BaseService<CarCostDef>, ICarCostDefService
    {
        public CarCostDefService(IRepository<CarCostDef> repository) : base(repository)
        {

        }
    }
}
