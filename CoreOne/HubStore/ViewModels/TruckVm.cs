using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class TruckVm
    {
        public int BaseId { get; set; }


        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string NameArab { get; set; }

        [Display(Name = "الاسم بالأنجليزية")]
        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string NameEng { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name = "رقم العربة")]
        public string CarPlate { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name = "رقم الشاسيه")]
        public string ChassisNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name = "كود المحرك")]
        public string EngineNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name = "موديل العربة")]
        public string CarModelNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name = "كود الرخصة")]
        public string RegCardNo { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "إنتهاء الرخصة فى :")]
        public DateTime EndOfRegDate { get; set; }

        public string Notes { get; set; }
        public int? EmployeeId { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        [Display(Name ="السائق")]
        public string DriverName { get; set; }

        [Display(Name ="السائق")]
        [Required(ErrorMessage ="من فضلك اختر السائق")]
        public int? DriverId { get; set; }

        //Lists
        public List<DriverDto> Drivers { get; set; }

    }
}
