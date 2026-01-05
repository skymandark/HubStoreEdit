using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class CreditPaymentDef : BaseObject
    {
        [Display(Name = "طريقة الدفع")]
        [Required(ErrorMessage = "برجاء ادخال طريقة الدفع بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "طريقة الدفع بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        [Display(Name = "الدفع بعد")]
        [Required(ErrorMessage = "برجاء ادخال الدفع بعد")]
        [Column(Order = 3)]
        public byte DayMonthStart { get; set; }

        [Display(Name = "الفترة")]
        [Required(ErrorMessage = "برجاء ادخال الفترة")]
        [Column(Order = 4)]
        public int DaysCount { get; set; }

        [Display(Name = "دفعة المقدم")]
        [Column(Order = 4)]
        public decimal? CreditDowenPayment { get; set; }

        [Display(Name = "عدد أيام الأجل")]
        [Column(Order = 5)]
        public int? CreditPeriodDays { get; set; }

        public ICollection<Supplier> Suppliers { get; set; }
    }
}
