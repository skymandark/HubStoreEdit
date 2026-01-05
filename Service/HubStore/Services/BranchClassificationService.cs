using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class BranchClassificationService : BaseService<BranchClassification>, IBranchClassificationService
    {
        public BranchClassificationService(IRepository<BranchClassification> repository) : base(repository)
        {

        }
    }
}
