using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ClientSubCategoryService : BaseService<ClientSubCategory> , IClientSubCategoryService
    {
        public ClientSubCategoryService(IRepository<ClientSubCategory> repository) : base(repository)
        {

        }
    }
}
