using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using DistrictTruckVm = HubStore.VM.DistrictTruckVm;

namespace HubStore.Components
{
    public class DistrictTruckViewComponant:ViewComponent
    {
      
        private readonly ITruckService _truckService;
        private readonly IDistrictTruckService _districtTruckService;
        public DistrictTruckViewComponant(IDistrictTruckService districtTruckService, ITruckService truckService)
        {
            _districtTruckService = districtTruckService;
            _truckService = truckService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int DistrictId=0)
        {
            var vm = new DistrictTruckVm();
            vm.TrucksData = _truckService.GetAll().Select(a => new TruckVm { BaseId = a.BaseId, NameArab = a.NameArab }).ToList();
            if (DistrictId > 0)
            {
                vm.SelectedValues = _districtTruckService.FindBy(a => a.DistrictId == DistrictId)
                    .Select(a =>  a.TruckId).Distinct().ToList();
            }

            return View("Default", vm);
        }

    }
}
