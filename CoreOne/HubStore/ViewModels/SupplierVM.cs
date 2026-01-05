using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SupplierVM
    {
        public int BaseId { get; set; }

        [Display(Name = " المورد")]
        [Required(ErrorMessage = "برجاء ادخال المورد بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = " المورد بالانجليزية")]
        [Required(ErrorMessage = "برجاء ادخال المورد بالإنجليزية")]
        public string Name_Eng { get; set; }

        [Display(Name = " الدولة")]
        [Required(ErrorMessage = "برجاء ادخال الدولة بالعربية")]
        public int CountryId { get; set; }

        public string CountryName { get; set; }

        [Display(Name = " المدينة")]
        [Required(ErrorMessage = "برجاء ادخال المدينة بالعربية")]
        public int CityId { get; set; }

        public string CityName { get; set; }

        [Display(Name = " العنوان")]
        public string Address { get; set; }

        [Display(Name = " الرقم البريدي")]
        public string PostalCode { get; set; }

        [Display(Name = " الهاتف")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public string Phone { get; set; }

        [Display(Name = " الفاكس")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public string Fax { get; set; }

        [Display(Name = " الموقع الالكتروني")]
        public string Website { get; set; }

        [Display(Name = " البريد الالكتروني")]
        public string Email { get; set; }

        [Display(Name = " مسؤول الاتصال")]
        public string CompanyPerson { get; set; }

        [Display(Name = " كود الموظف")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? EmployeeId { get; set; }

        [Display(Name = " اسم الموظف")]
        public String EmployeeName { get; set; }

        [Display(Name = " نوع المورد")]
        [Required(ErrorMessage = "برجاء ادخال نوع المورد")]
        public int SupplierCategoryId { get; set; }

        public string SupplierCategoryName { get; set; }

        [Display(Name = " محدد التعامل مع المورد")]
        public int? TradePolicyId { get; set; }

        public string TradePolicyName { get; set; }

        [Display(Name = "ايقاف")]
        [Required(ErrorMessage = "برجاء ادخال ايقاف")]
        public bool? Blocked { get; set; }

        //[Display(Name = "الحساب المسدد")]
        //[Required(ErrorMessage = "برجاء تحديد الحساب المسدد")]
        //public bool? OnBehalf { get; set; }

        [Display(Name = "رقم الحساب ببرنامج الحسابات")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public long? AccountId { get; set; }

        [Display(Name = "اسم الحساب")]
        public string AccountName { get; set; }

        //[Display(Name = "كود حساب الدفع البديل")]
        //[RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        //[Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        //public long? OnBehalfAccountId { get; set; }

        //[Display(Name = "اسم حساب الدفع البديل")]
        //public string OnBehalfAccountName { get; set; }

        [Display(Name = "السجل التجاري")]
        public string CommercialReg { get; set; }

        [Display(Name = "البطافة الضريبية")]
        public string TaxReg { get; set; }

        [Display(Name = " شامل ضريبة المبيعات")]
        public bool? VatIncluded { get; set; }

        [Display(Name = "طريقة الدفع")]
        public int? CreditPaymentDefId { get; set; }

        public string CreditPaymentDefName { get; set; }

        [Display(Name = "مورد دولي")]
        public bool? InternationalSupplier { get; set; }

        [Display(Name = "الأهمية")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? Periority { get; set; }

        [Display(Name = "فترة التوريد")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? SupplyPeriodDays { get; set; }

        [Display(Name = "طريقة الشحن")]
        [Required(ErrorMessage = "برجاء تحديد طريقة الشحن")]
        public int ShipmentTypeId { get; set; }

        public int ShipmentTypeName { get; set; }

        [Display(Name = "نسبة خصم قيمة")]
        [RegularExpression("^[0-9]*([.][0-9]{1,3})?$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public decimal? ValueDiscount { get; set; }

        [Display(Name = " أقل قيمة يتم عليها الخصم")]
        [RegularExpression("^[0-9]*([.][0-9]{1,3})?$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public decimal? MinValue { get; set; }

        [Display(Name = " خصم تعجيل الدفع")]
        [RegularExpression("^[0-9]*([.][0-9]{1,3})?$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public decimal? PaymentDiscount { get; set; }

        [Display(Name = " أقل مدة للحصول على خصم التعجيل")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? MinPaymentDays { get; set; }

        [Display(Name = " فترة التوصيل")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public int? DeliveryPeriodDays { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "يوم المطالبة")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public int? SupplierClaimDay { get; set; }

        [Display(Name = "رقم التعامل")]
        public decimal? Target { get; set; }

        [Display(Name = "فترة السداد")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public int? PaymentPeriod { get; set; }

        [Display(Name = "فرع الشركة")]
        [Required(ErrorMessage = "برجاء ادخال  فرع الشركة")]
        public string CompanyBranchName { get; set; }

        [Display(Name = "عدد الأيام")]
        public int? ClaimDaysCount { get; set; }

        [Required(ErrorMessage = "برجاء ادخال  نوع المطالبة")]
        public int ClaimType { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? LastClaimDate { get; set; }

        public SelectList Countries { get; set; }
        public SelectList ContactPersonTypesList { get; set; }

        [Display(Name = "نوع المسؤول")]
        [Required(ErrorMessage = "برجاء تحديد  نوع المسؤول")]
        public int ContactPersonTypeId { get; set; }
        public SelectList Cities { get; set; }

        public SelectList SupplierCategories { get; set; }

        public SelectList TradePolicies { get; set; }

        public SelectList CreditPaymentDefs { get; set; }

        public SelectList ShipmentTypes { get; set; }

        //public List<SelectListItem> OnBehalfSelect { get; set; }

        public List<SelectListItem> VatIncludedSelect { get; set; }


        public List<SelectListItem> NoWithholdingTaxSelect { get; set; }

        public List<SelectListItem> InternationalSupplierSelect { get; set; }

        public List<SelectListItem> BlockedSelect { get; set; }
        public bool NoWithholdingTax { get; set; }

        [Display(Name = " رقم الملف الضريبة")]
        [StringLength(30, ErrorMessage = "لا يمكن أن تتعدي 30 حرف")]
        public string VatFileNo { get; set; }

    }

    public class SupplierDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
    }

}
