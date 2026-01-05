using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SubItem : BaseObject
    {
        //[Display(Name = "القسم الرئيسى")]
        //[Required(ErrorMessage = "برجاء إختيار القسم")]
        //[Column(Order = 1)]
        //public int SectionId { get; set; }

        //[ForeignKey("SectionId")]
        //[Display(Name = "القسم الرئيسى")]
        //public Section Section { get; set; }


        //[Display(Name = "القسم الفرعى")]
        //[Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        //[Column(Order = 2)]
        //public int MainItemId { get; set; }


        //[ForeignKey("MainItemId")]
        //[Display(Name = "القسم الفرعى")]
        //public MainItem MainItem { get; set; }


        [Display(Name = "مجموعة الصنف")]
        [Required(ErrorMessage = "برجاء ادخال اسم مجموعة الصنف")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 3)]
        public string SubItemName { get; set; }


        [Display(Name = "الوصف")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 4)]
        public string SubItemDescription { get; set; }


        [Display(Name = "يتفرع منه صنف فرعي آخر؟")]
        [Column(Order = 5)]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم مجموعة الصنف الأصغر")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 6)]
        public string ChildSubItemName { get; set; }
    }
}
