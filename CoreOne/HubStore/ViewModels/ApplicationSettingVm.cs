using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreOne.HubStore.ViewModels
{
    public class ApplicationSettingVm
    {
        public int BaseId { get; set; }

        [Display(Name = "نوع الخاصية")]
        public int? FlagTypeId { get; set; }

        [Display(Name = "نوع الخاصية")]
        public string FlagTypeName { get; set; }

        //[Display(Name = "كود الخاصية")]
        //public int PharmacyFlagMasterId { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "اسم الخاصية الفرعية")]
        [Required(ErrorMessage = "برجاء ادخال اسم الخاصية الفرعية")]
        public string FlagDetailName { get; set; }


        [Display(Name = "يتطلب ادخالها؟")]
        public bool? IsRequired { get; set; }

        public string Notes { get; set; }


        [Display(Name = "اسم الخاصية")]
        public string FlagMasterName { get; set; }

        [Display(Name = "عدد القيم")]
        public int? FlagCount { get; set; }


        public int? Count { get; set; }

        public IList<ApplicationSettingDetail> ApplicationSettingDetailList { get; set; }
        public IList<ApplicationSettingValue> ApplicationSettingValueList { get; set; }

        public IEnumerable<FlagType> FlagTypeList { get; set; }

        public ApplicationSettingMaster ApplicationSettingMaster { get; set; }
        public ApplicationSettingDetail ApplicationSettingDetail { get; set; }
        public ApplicationSettingValue ApplicationSettingValue { get; set; }
        public FlagType FlagType { get; set; }

        [Display(Name = "يجب اختيار قيمة واحدة فقط")]
        public bool? OneSelection { get; set; }

    }
    public class FlagMasterVm
    {
        public int BaseId { get; set; }
        public string FlagMasterName { get; set; }
        public int? FlagCount { get; set; }
        public string OneSelection { get; set; }
    }
    public class FlagDetailVm
    {
        public int BaseId { get; set; }

        [Display(Name = "اسم الخاصية")]
        public int FlagMasterId { get; set; }
        public string FlagMasterName { get; set; }

        [Display(Name = "نوع الخاصية")]
        public int? FlagTypeId { get; set; }

        [Display(Name = "نوع الخاصية")]
        public string FlagTypeName { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "اسم الخاصية الفرعية")]
        public string FlagDetailName { get; set; }

        [Display(Name = "يتطلب ادخالها؟")]
        public bool? IsRequired { get; set; }

        public string IsRequiredName { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "القيمة")]
        public string FlagValue { get; set; }
        public bool? OneSelection { get; set; }
    }
}
