using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class MainItemFlagDefVm
    {
        [Display(Name = "الكود")]
        public int BaseId { get; set; }

        [Display(Name = "نوع الخاصية")]
        public string FlagNatureName { get; set; }



        [Display(Name = "طبيعة الخاصية")]
        public string FlagTypeName { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }




        [Display(Name = "اسم الخاصية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية")]
        public string MainItemFlagDefName { get; set; }


        public IEnumerable<FlagNature> FlagNatureList { get; set; }
        public IEnumerable<FlagType> FlagTypeList { get; set; }


        public MainItemFlagDef MainItemFlagDef { get; set; }
        public List<string> MainItemFlagDefList { get; set; }


    }
}
