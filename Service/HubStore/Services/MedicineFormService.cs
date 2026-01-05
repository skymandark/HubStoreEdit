using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class MedicineFormService : BaseService<MedicineForm> , IMedicineFormService
    {
        public MedicineFormService(IRepository<MedicineForm> repository) : base(repository)
        {
        }
    }
}
