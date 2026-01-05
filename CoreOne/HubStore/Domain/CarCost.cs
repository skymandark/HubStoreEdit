using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class CarCost : BaseObject
    {
        public int TruckId { get; set; }
        public int CarCostDefId { get; set; }

        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal KmNumber { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ProcessDate { get; set; }

        // Relations
        [ForeignKey(nameof(TruckId))]
        public Truck Truck { get; set; }

        [ForeignKey(nameof(CarCostDefId))]
        public CarCostDef CarCostDef { get; set; }
    }
}
