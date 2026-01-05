using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SubItemFlagType : BaseObject
    {
        [Display(Name = "مجموعة الصنف")]
        [Required(ErrorMessage = "برجاء اختيار اسم مجموعة الصنف")]
        [Column(Order = 1)]
        public int SubItemId { get; set; }

        [ForeignKey("SubItemId")]
        [Display(Name = "مجموعة الصنف")]
        public virtual SubItem SubItem { get; set; }


        [Column(Order = 2)]
        [Display(Name = "نوع الخاصية")]
        public int FlagNatureId { get; set; }


        [ForeignKey("FlagNatureId")]
        [Display(Name = "نوع الخاصية")]
        public virtual FlagNature FlagNature { get; set; }


        [Column(Order = 3)]
        [Display(Name = "طبيعة الخاصية")]
        public int FlagTypeId { get; set; }


        [ForeignKey("FlagTypeId")]
        [Display(Name = "طبيعة الخاصية")]
        public virtual FlagType FlagType { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء اختيار الخاصية")]
        [Column(Order = 4)]
        public int SubItemFlagDefId { get; set; }


        [ForeignKey("SubItemFlagDefId")]
        [Display(Name = "اسم الخاصية")]
        public virtual SubItemFlagDef SubItemFlagDef { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Column(Order = 5)]
        public int SubItemFlagDetailId { get; set; }


        [ForeignKey("SubItemFlagDetailId")]
        [Display(Name = "اسم الخاصية")]
        public virtual SubItemFlagDetail SubItemFlagDetail { get; set; }



        [Display(Name = "الاسم")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 6)]
        public string FlagText { get; set; }


        [Display(Name = "القيمة")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 7)]
        public string FlagTextValue { get; set; }

    }
}
