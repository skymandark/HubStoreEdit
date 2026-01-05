using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class TrafficLineDto
    {
        public int BaseId { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل اسم المنطقة")]
        [Display(Name = "المنطقة")]
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل اسم خط السير")]
        [Display(Name = "اسم خط السير")]
        public string NameArab { get; set; }
        public string Notes { get; set; }
        public List<DistrictVM> Districts { get; set; }
    }

   
}
