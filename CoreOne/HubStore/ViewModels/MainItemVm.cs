using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class MainItemVm
    {
        [Display(Name = "الكود")]
        public int BaseId { get; set; }


        [Display(Name = "اسم القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء ادخال القسم")]
        [Column(Order = 1)]
        public int SectionId { get; set; }


        [Display(Name = "اسم القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء اختيار القسم الرئيسي")]
        public string SectionName { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم الفرعى")]
        [Required(ErrorMessage = "برجاء ادخال اسم الصنف")]
        public string MainItemName { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "الوصف")]
        public string MainItemDescription { get; set; }



        [Display(Name = "يتفرع منه قسم فرعي آخر؟")]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعى المتفرع")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string ChildMainItemName { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        public MainItem MainItem { get; set; }
        public IEnumerable<Section> SectionList { get; set; }
        public List<string> MainItemList { get; set; }
    }

    public class MainItemDto
    {
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
    }
}
