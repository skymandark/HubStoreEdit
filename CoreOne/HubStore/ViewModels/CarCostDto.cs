using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class CarCostDto
    {
        public int BaseId { get; set; }

        [Required(ErrorMessage ="من فضلك اختر السيارة")]
        [Display(Name = "السيارة")]
        public int TruckId { get; set; }
        public string TruckName { get; set; }

        [Required(ErrorMessage = "من فضلك اختر نوع التكلفة")]
        [Display(Name = "نوع التكلفة")]
        public int CarCostDefId { get; set; }
        public string CarCostDefName { get; set; }
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        [Display(Name = "الوصف")]
        public string Description { get; set; }


        [Required(ErrorMessage = "من فضلك ادخل المبلغ")]
        [Display(Name = "المبلغ")]
        public decimal Amount { get; set; }


        [Required(ErrorMessage = "من فضلك ادخل عدد الكيلومترات")]
        [Display(Name = "عدد الكيلومترات")]
        public decimal KmNumber { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required(ErrorMessage = "من فضلك ادخل تاريخ العملية")]
        [Display(Name = "تاريخ العملية")]
        public DateTime ProcessDate { get; set; }

        // Lists
        public List<TruckVm> Trucks { get; set; }
        public List<CarCostDef> CarCostDefs { get; set; }


    }
}
