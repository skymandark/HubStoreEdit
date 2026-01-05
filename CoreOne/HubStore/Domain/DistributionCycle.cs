using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class DistributionCycle : BaseObject
    {

        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }

        public int TrafficLineId { get; set; }
        public int TruckId { get; set; }
        public int? DriverId { get; set; }
        public int DayId { get; set; }

       

        // Relations

        [ForeignKey(nameof(TrafficLineId))]
        public TrafficLine TrafficLine { get; set; }

        [ForeignKey(nameof(TruckId))]
        public Truck Truck { get; set; }

        [ForeignKey(nameof(DayId))]
        public Day Day { get; set; }
    }
}
