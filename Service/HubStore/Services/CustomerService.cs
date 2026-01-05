using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class CustomerService : BaseService<Customer> , ICustomerService
    {
        public CustomerService(IRepository<Customer> repository) : base(repository)
        {

        }
    }
}
