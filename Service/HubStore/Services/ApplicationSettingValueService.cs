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
    public class ApplicationSettingValueService : BaseService<ApplicationSettingValue> , IApplicationSettingValueService
    {
        public ApplicationSettingValueService(IRepository<ApplicationSettingValue> repository) : base(repository)
        {
        }
    }
}
