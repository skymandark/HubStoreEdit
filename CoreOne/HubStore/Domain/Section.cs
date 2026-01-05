using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Section : BaseObject
    {
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء ادخال القسم")]
        [Column(Order = 1)]
        public string SectionName { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "الوصف")]
        [Column(Order = 2)]
        public string SectionDescription { get; set; }


        [Display(Name = "يتفرع منه قسم آخر؟")]
        [Column(Order = 3)]
        public bool? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعي")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 4)]
        public string ChildSectionName { get; set; }

        [Display(Name = "نوع القسم الرئيسي")]
        //[Required(ErrorMessage = "برجاء ادخال نوع القسم الرئيسي")]
        public int? SectionTypeId { get; set; }

        [ForeignKey("SectionTypeId")]
        public SectionType SectionType { get; set; }

    }
}
