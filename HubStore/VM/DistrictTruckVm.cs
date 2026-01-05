using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HubStore.VM
{
    public class DistrictTruckVm
    {
        public int BaseId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء اختيار المنطقة")]
        public int DistrictId { get; set; }

        public int TruckId { get; set; }


        [Display(Name = "المنطقة")]
        public string DistrictName { get; set; }

      

        public int TruckName { get; set; }

        //public DistrictTruck DistrictTruck { get; set; }
        //public District District { get; set; }

        public IEnumerable<string> DistrictStringList { get; set; }

        //public IEnumerable<District> DistrictList { get; set; }
        //public IEnumerable<Truck> TruckList { get; set; }


        public List<int> SelectedValues { get; set; }
        public List<TruckVm> TrucksData { get; set; }

    }
}
