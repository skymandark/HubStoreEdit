using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MedicalStore.Services
{
    public class ClientNationalityService : BaseService<ClientNationality>,IClientNationalityService
    {
        public ClientNationalityService(IRepository<ClientNationality> repository) : base(repository)
        {

        }

    }
}
