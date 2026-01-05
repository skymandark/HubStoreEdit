using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class MainItem : BaseObject
    {
        //[Display(Name = "اسم القسم الرئيسي")]
        //[Required(ErrorMessage = "برجاء ادخال القسم الرئيسي")]
        //[Column(Order = 1)]
        //public int SectionId { get; set; }


        //[ForeignKey("SectionId")]
        //[Display(Name = "اسم القسم الرئيسي")]
        //public Section Section { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم الفرعى")]
        [Required(ErrorMessage = "برجاء ادخال اسم الصنف")]
        [Column(Order = 2)]
        public string MainItemName { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "الوصف")]
        [Column(Order = 3)]
        public string MainItemDescription { get; set; }



        [Display(Name = "يتفرع منه قسم فرعي آخر؟")]
        [Column(Order = 4)]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعى المتفرع")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 5)]
        public string ChildMainItemName { get; set; }
    }
}
