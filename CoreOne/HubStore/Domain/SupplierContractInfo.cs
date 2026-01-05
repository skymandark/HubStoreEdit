using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierContractInfo: BaseObject
    {
        [Display(Name = "المورد")]
        [Required(ErrorMessage = "برجاء تحديد المورد ")]
        [Column(Order = 1)]
        public int SupplierId { get; set; }

        [Display(Name = "جهة الاتصال")]
        [Required(ErrorMessage = "برجاء ادخال اسم جهة الاتصال")]
        [Column(Order = 2)]
        public string Name_Arab { get; set; }

        [Display(Name = "رقم الهاتف")]
        [Column(Order = 3)]
        public string Phone { get; set; }

        [Display(Name = "رقم الفاكس")]
        [Column(Order = 4)]
        public string Fax { get; set; }

        [Display(Name = "البريد الالكتروني")]
        [Column(Order = 5)]
        public string Email { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
    }
}
