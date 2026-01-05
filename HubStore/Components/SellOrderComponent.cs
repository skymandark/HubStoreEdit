using AutoMapper;
using CoreOne.HubStore.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HubStore.Components
{
    public class SellOrderComponent : ViewComponent
    {
 
        private readonly IRequestService _requestService;
        private readonly IMapper _mapper;

        public SellOrderComponent(IRequestService requestService, IMapper mapper)
        {
            _requestService = requestService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id, string action, string controller, string ApproveLink, int ApproveDefId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            CoreOne.HubStore.ViewModels.StepPartialViewModel model = new CoreOne.HubStore.ViewModels.StepPartialViewModel
            {
                id = id,
                action = action,
                controller = controller,
                ApproveLink = ApproveLink,
                ApproveDefId = ApproveDefId,
                Statuses = _requestService.Approve_GetUserStepStatuses(id)
            };
           
            return View("Default", model);
        }
    }
}
