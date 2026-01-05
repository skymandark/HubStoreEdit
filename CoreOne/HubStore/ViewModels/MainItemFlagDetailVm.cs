using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class MainItemFlagDetailVm
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "نوع الخاصية")]
        public string FlagNatureName { get; set; }

        [Display(Name = "طبيعة الخاصية")]
        public string FlagTypeName { get; set; }


        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "اسم الخاصية")]
        public string MainItemFlagDefName { get; set; }


        [Display(Name = "الخاصية الفرعية ")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية الفرعية")]
        public string MainItemFlagDetailsName { get; set; }


        [Display(Name = "عدد الخصائص المطلوبة")]
        public int? FlagTypeCount { get; set; }


        [Display(Name = "يتطلب دخول قيمة؟")]
        public bool? IsRequired { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        public IEnumerable<FlagNature> FlagNatureList { get; set; }
        public IEnumerable<FlagType> FlagTypeList { get; set; }
        public IEnumerable<MainItemFlagDef> MainItemFlagDefList { get; set; }


        public MainItemFlagDetail MainItemFlagDetail { get; set; }
        public List<string> MainItemFlagDetailList { get; set; }

    }
}
