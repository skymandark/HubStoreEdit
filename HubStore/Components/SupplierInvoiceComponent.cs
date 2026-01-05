using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CoreOne.HubStore.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoreOne.HubStore.ViewModels;

namespace HubStore.Components
{
    public class SupplierInvoiceComponent : ViewComponent
    {
        private readonly IRequestService _requestService;
        private readonly IMapper _mapper;

        public SupplierInvoiceComponent(IRequestService requestService, IMapper mapper)
        {
            _requestService = requestService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id, string action, string controller, string ApproveLink, int ApproveDefId)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            StepPartialViewModel model = new StepPartialViewModel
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
