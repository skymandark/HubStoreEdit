using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class SectionVm
    {
        [Display(Name = "كود")] 
        public int BaseId { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء ادخال القسم")]
        public string SectionName { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "الوصف")]
        public string SectionDescription { get; set; }


        [Display(Name = "يتفرع منه قسم آخر؟")]
        public bool? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعي")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string ChildSectionName { get; set; }

        [Display(Name = "نوع القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء ادخال نوع القسم الرئيسي")]
        public int? SectionTypeId { get; set; }
        public string SectionTypeName { get; set; }

        public SectionType SectionType { get; set; }
        public List<SectionType> SectionList { get; set; }
    }

    public class SectionDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }
    }
}
