using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using System.Threading.Tasks;
using System.Threading;

namespace CoreOne.HubStore.Contracts
{
    public interface IBranchService : IBaseService<Branch>
    {
        IEnumerable<BranchDto> GetAllBranches();
    }
}
