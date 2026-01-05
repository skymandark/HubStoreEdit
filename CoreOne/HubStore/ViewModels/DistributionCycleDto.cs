using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class DistributionCycleDto
    {
        public int BaseId { get; set; }

        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }

        [Display(Name = "خط السير")]
        [Required(ErrorMessage = "من فضلك اختر خط السير")]
        public int TrafficLineId { get; set; }
        public string TrafficLineName { get; set; }

        [Display(Name = "السيارة")]
        [Required(ErrorMessage = "من فضلك اختر السيارة ")]
        public int TruckId { get; set; }

        [Display(Name = "السواق")]
        [Required(ErrorMessage = "من فضلك اختر السواق")]
        public int? DriverId { get; set; }

        [Display(Name = "يوم")]
        public int DayId { get; set; }

        public string DistrictName { get; set; }
        public string TruckName { get; set; }
        public string DriverName { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل  يوم واحد على الأقل")]
        [Display(Name = "عدد الأيام")]
        public int DaysCount { get; set; }

        public CycleTableDto cycle { get; set; }
        public int? Count { get; set; }

        // Lists
        public List<TrafficLineDto> TrafficLines { get; set; }
        public List<Day> Days { get; set; }
        public List<TruckVm> Trucks { get; set; }
        public List<DriverDto> Drivers { get; set; }
        public List<CycleTableDto> cycles { get; set; }

    }

    public class DriverDto
    {
        public long BaseId { get; set; }
        public string NameArab { get; set; }
    }

    public class CycleTableDto
    {
        public int BaseId { get; set; }
        public int Serial { get; set; }
        public int TruckId { get; set; }
        public long? DriverId { get; set; }
        public int DayId { get; set; }

        [Required(ErrorMessage = "وقت البداية مطلوب")]
        public TimeSpan FromTime { get; set; }

        [Required(ErrorMessage = "وقت النهاية مطلوب")]
        public TimeSpan ToTime { get; set; }

        public List<Day> Days { get; set; }
        public List<TruckVm> Trucks { get; set; }
        public List<DriverDto> Drivers { get; set; }
    }


}
