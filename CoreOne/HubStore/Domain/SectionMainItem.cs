using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SectionMainItem : BaseObject
    {
        [Display(Name = "اسم القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء ادخال القسم الرئيسي")]
        public int SectionId { get; set; }


        [ForeignKey("SectionId")]
        [Display(Name = "اسم القسم الرئيسي")]
        public Section Section { get; set; }



        [Display(Name = "اسم القسم الفرعى")]
        [Required(ErrorMessage = "برجاء ادخال القسم الفرعى")]
        public int MainItemId { get; set; }


        [ForeignKey("MainItemId")]
        [Display(Name = "اسم القسم الفرعى")]
        public MainItem MainItem { get; set; }



    }
}
