using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class BranchContractInfo:BaseObject
    {
        [Display(Name = "الفرع")]
        [Required(ErrorMessage = "برجاء تحديد الفرع ")]
        [Column(Order = 1)]
        public int BranchId { get; set; }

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

        [Display(Name = "كود الموظف")]
        [Column(Order = 6)]
        public int EmployeeId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

    }
}
