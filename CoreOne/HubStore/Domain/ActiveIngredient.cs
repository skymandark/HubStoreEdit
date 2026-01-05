using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ActiveIngredient : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم المادة الفعالة")]
        [Required(ErrorMessage = "برجاء ادخال الفعالة")]
        [Column(Order = 1)]
        public string ActiveIngredientName { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم الشركة المصنعة")]
        [Column(Order = 2)]
        public string ManufactureCompanyName { get; set; }


        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        [Display(Name = "عنوان الشركة المصنعة")]
        [Column(Order = 3)]
        public string ManufactureCompanyAddress { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "موقع الشركة المصنعة")]
        [Column(Order = 4)]
        public string ManufactureCompanyWebsite { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "ايميل الشركة المصنعة")]
        [Column(Order = 5)]
        public string ManufactureCompanyEmail{ get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "بديل المادة الفعالة")]
        [Column(Order = 6)]
        public string SubstituteActiveIngredient { get; set; }

    }
}   
