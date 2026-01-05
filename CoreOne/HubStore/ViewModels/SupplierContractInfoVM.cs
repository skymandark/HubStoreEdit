using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierContractInfoVM
    {
        public int BaseId { get; set; }

        [Display(Name = "المورد")]
        [Required(ErrorMessage = "برجاء تحديد المورد ")]
        public int SupplierId { get; set; }

        [Display(Name = "جهة الاتصال")]
        [Required(ErrorMessage = "برجاء ادخال اسم جهة الاتصال")]
        public string Name_Arab { get; set; }

        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; }

        [Display(Name = "رقم الفاكس")]
        public string Fax { get; set; }

        [Display(Name = "البريد الالكتروني")]
        public string Email { get; set; }

        public string Notes { get; set; }
    }
}
