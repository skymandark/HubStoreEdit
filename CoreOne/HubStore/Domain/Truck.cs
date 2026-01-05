using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Truck : BaseObject
    {
        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string NameArab { get; set; }

        [Display(Name = "الاسم بالعربي")]
        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string NameEng { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string CarPlate { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string ChassisNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string EngineNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string CarModelNo { get; set; }

        [StringLength(255, ErrorMessage = "لا يمكن أن تتعدي 255 حرف")]
        public string RegCardNo { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime EndOfRegDate { get; set; }


        public int? DriverId { get; set; }


    }
}
