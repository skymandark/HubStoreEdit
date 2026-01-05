using System.Linq;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using DevExtreme.AspNet.Data;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static HubStore.Helpers.Helpers;

namespace HubStore.Controllers
{
    [Authorize]
    public class ClientInvoicesReportController : Controller
    {
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IClientInvoiceDetailService _clientInvoiceDetailService;

        public ClientInvoicesReportController(IClientInvoiceHeaderService clientInvoiceHeaderService, IClientInvoiceDetailService clientInvoiceDetailService)
        {
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientInvoiceDetailService = clientInvoiceDetailService;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userCanDo = new UserCanDoDto()
            {
                ExportExcel = UserCanDo(userId, UserFlagData.ExportExcel)  // User Can Export Excel
            };
            return View(userCanDo);
        }

        public IActionResult Read(DataSourceLoadOptions loadOptions)
        {
            var data = DataSourceLoader.Load(_clientInvoiceHeaderService.GetClientInvoiceHeaderInDetail().OrderBy(x => x.BaseId), loadOptions);
            return Json(data);
        }

        public IActionResult Details(int id)
        {
            var data = _clientInvoiceDetailService.GetClientInvoiceReport(id);
            return View(data);
        }
    }
}