using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class MainItemFlagTypeVm
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        public string MainItemName { get; set; }

        [Display(Name = "نوع الخاصية")]
        public string FlagNatureName { get; set; }

        [Display(Name = "طبيعة الخاصية")]
        public string FlagTypeName { get; set; }


        [Display(Name = "اسم الخاصية")]
        public string MainItemFlagDefName { get; set; }



        [Display(Name = "الخاصية الفرعية")]
        public string MainItemFlagDetailName { get; set; }



        [Display(Name = "الاسم")]
        public string FlagText { get; set; }


        [Display(Name = "القيمة")]
        public string FlagTextValue { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }



        public IEnumerable<FlagNature> FlagNatureList { get; set; }
        public IEnumerable<FlagType> FlagTypeList { get; set; }
        public IEnumerable<MainItemFlagDef> MainItemFlagDefList { get; set; }
        public IEnumerable<MainItemFlagDetail> MainItemFlagDetailList { get; set; }
        public IEnumerable<MainItem> MainItemList { get; set; }

        public MainItemFlagType MainItemFlagType { get; set; }
        public List<string> MainItemFlagTypeList { get; set; }
    }
}
