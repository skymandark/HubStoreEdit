using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class BranchVM
    {
        public int BaseId { get; set; }
        public string BranchTypeName { get; set; }
        public string CityName { get; set; }
        public string DistrictName { get; set; }
        public string CountryName { get; set; }

        [Display(Name = "الدولة")]
        [Required(ErrorMessage = "برجاء تحديد الدولة ")]
        public int CountryId { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }
        [Display(Name = "الفرع")]
        [Required(ErrorMessage = "برجاء ادخال اسم الفرع بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = "الفرع بالانجليزية")]
        public string Name_Eng { get; set; }

        [Display(Name = "نوع الفرع")]
        [Required(ErrorMessage = "برجاء تحديد نوع الفرع ")]
        public int BranchTypeId { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        public int CityId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء تحديد المنطقة ")]
        public int DistrictId { get; set; }

        [Display(Name = "العنوان")]
        public string Address { get; set; }

        [Display(Name = "احداثي خط الطول")]
        public string Long { get; set; }

        [Display(Name = "احداثي خط العرض")]
        public string Lat { get; set; }

        [Display(Name = "رابط خريطة جوجل")]
        public string Gmap { get; set; }

        [Display(Name = "أرقام هواتف الفرع")]
        public string Phone { get; set; }

        [Display(Name = "البريد الالكتروني")]
        public string Email { get; set; }


        [Display(Name = "لا يدخل في تجديد الرصيد")]
        public bool NoReplenishment { get; set; }

        [Display(Name = "عدد ساعات التوصيل")]
        public int? DeliveryHour { get; set; }

        [Display(Name = "أمانات؟")]
        public bool? IsBurned { get; set; }

        [Display(Name = "رقم الحساب ببرنامج الحسابات")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? AccountId { get; set; }

        public SelectList BranchTypes { get; set; }
        public SelectList Countries { get; set; }
        public SelectList Cities { get; set; }
        public SelectList Districts { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "رخصة")]
        public string License { get; set; }
        public int? DocHeaderId { get; set; }

        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        public string UserDesc { get; set; }

        public bool? Hide { get; set; }
    }

    public class BranchNames
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
    }
}
