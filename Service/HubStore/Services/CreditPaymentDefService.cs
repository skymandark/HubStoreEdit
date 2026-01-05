using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class CreditPaymentDefService : BaseService<CreditPaymentDef>, ICreditPaymentDefService
    {
        public CreditPaymentDefService(IRepository<CreditPaymentDef> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
