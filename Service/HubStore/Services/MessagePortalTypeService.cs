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
    public class MessagePortalTypeService : BaseService<MessagePortalType>, IMessagePortalTypeService
    {
        public MessagePortalTypeService(IRepository<MessagePortalType> repository) : base(repository)
        {

        }
    }
}
