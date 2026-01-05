using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Dtos;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HubStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesApiController : ControllerBase
    {
        private readonly IBranchService _branchService;

        public BranchesApiController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpGet("GetBranches")]
        public ActionResult<IEnumerable<BranchDto>> GetAll()
        {
            var branches = _branchService.GetAllBranches();
            return Ok(branches);
        }
    }
}
