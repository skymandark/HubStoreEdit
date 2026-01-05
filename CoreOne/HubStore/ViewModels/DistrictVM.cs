using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class DistrictVM
    {
        public int BaseId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء ادخال اسم المنطقة بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = "المنطقة بالانجليزية")]
        public string Name_Eng { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        public int CityId { get; set; }

        public string CityName { get; set; }

        [Display(Name = "الدولة")]
        [Required(ErrorMessage = "برجاء تحديد الدولة ")]
        public int CountryId { get; set; }

        public string CountryName { get; set; }

        public int TruckId { get; set; }

        public int TruckName { get; set; }
        public List<int> SelectedValues { get; set; }
        public SelectList AllValues { get; set; }

        public SelectList Countries { get; set; }

        public SelectList Cities { get; set; }

        public int? DocHeaderId { get; set; }

        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        public string UserDesc { get; set; }

        public bool? Hide { get; set; }
    }
}
