using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class SubItemVm
    {
        [Display(Name = "الكود")]
        public int BaseId { get; set; }

        [Display(Name ="القسم الرئيسى")]
        public int SectionId { get; set; }

        [Display(Name = "القسم الفرعى")]
        public int MainItemId { get; set; }

        [Display(Name = "القسم الرئيسي")]
        [Required(ErrorMessage = "برجاء اختيار القسم الرئيسي")]
        public string SectionName { get; set; }

        [Display(Name = "القسم الفرعى")]
        [Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        public string MainItemName { get; set; }


        [Display(Name = "مجموعة الصنف")]
        [Required(ErrorMessage = "برجاء ادخال اسم مجموعة الصنف")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string SubItemName { get; set; }


        [Display(Name = "الوصف")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string SubItemDescription { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        [Display(Name = "يتفرع منه صنف فرعي آخر؟")]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم مجموعة الصنف الأصغر")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string ChildSubItemName { get; set; }

        [Display(Name = "القسم الفرعى")]


        public SubItem SubItem { get; set; }
        public IEnumerable<Section> SectionsList { get; set; }
        public IEnumerable<MainItem> MainItemList { get; set; }
        public List<string> SubItemList { get; set; }
    }

    public class SubItemDto
    {
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }
    }
}
