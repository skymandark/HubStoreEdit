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
    public class SupplierClaimContentService : BaseService<SupplierClaimContent> , ISupplierClaimContentService
    {
        public SupplierClaimContentService(IRepository<SupplierClaimContent> repository) : base(repository)
        {
        }
    }
}
