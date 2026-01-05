using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class CityService : BaseService<City>, ICityService
    {
        public CityService(IRepository<City> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
