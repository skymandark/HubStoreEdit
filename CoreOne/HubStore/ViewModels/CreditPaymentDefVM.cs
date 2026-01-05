using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class CreditPaymentDefVM
    {
        public int BaseId { get; set; }

        [Display(Name = "طريقة الدفع")]
        [Required(ErrorMessage = "برجاء ادخال طريقة الدفع بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = "طريقة الدفع بالانجليزية")]
        public string Name_Eng { get; set; }

        [Display(Name = "الدفع بعد")]
        [Required(ErrorMessage = "برجاء ادخال الدفع بعد")]
        public byte DayMonthStart { get; set; }

        [Display(Name = "الفترة")]
        [Required(ErrorMessage = "برجاء ادخال الفترة")]
        public int DaysCount { get; set; }

        [Display(Name = "دفعة المقدم")]
        public decimal? CreditDowenPayment { get; set; }

        [Display(Name = "عدد أيام الأجل")]
        public int? CreditPeriodDays { get; set; }
        public string Notes { get; set; }
    }
}
