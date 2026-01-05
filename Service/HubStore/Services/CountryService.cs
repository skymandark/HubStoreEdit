using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class CountryService : BaseService<Country>, ICountryService
    {
        public CountryService(IRepository<Country> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
