using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class RequestDefService : BaseService<RequestDef>, IRequestDefService
    {
        public RequestDefService(IRepository<RequestDef> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
