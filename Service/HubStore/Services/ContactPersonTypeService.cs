using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class ContactPersonTypeService : BaseService<ContactPersonTypes>, IContactPersonTypeService
    {
        public ContactPersonTypeService(IRepository<ContactPersonTypes> repository) : base(repository)
        {
            _repository = repository;
        }
    }

    
}
