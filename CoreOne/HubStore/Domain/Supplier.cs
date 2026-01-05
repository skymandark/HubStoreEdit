using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Supplier : BaseObject
    {
        [Display(Name = "  المورد")]
        [Required(ErrorMessage = "برجاء ادخال المورد بالعربية")]
        public string Name_Arab { get; set; }

        [Display(Name = " المورد بالانجليزية")]
        public string Name_Eng { get; set; }

        [Display(Name = " الدولة")]
        [Required(ErrorMessage = "برجاء ادخال الدولة بالعربية")]
        public int CountryId { get; set; }

        [Display(Name = " المدينة")]
        [Required(ErrorMessage = "برجاء ادخال المدينة بالعربية")]
        public int CityId { get; set; }

        [Display(Name = " العنوان")]
        public string Address { get; set; }

        [Display(Name = " الرقم البريدي")]
        public string PostalCode { get; set; }

        [Display(Name = " الهاتف")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public string Phone { get; set; }

        [Display(Name = " الفاكس")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, double.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public string Fax { get; set; }

        [Display(Name = " الموقع الالكتروني")]
        public string Website { get; set; }

        [Display(Name = " البريد الالكتروني")]
        public string Email { get; set; }

        [Display(Name = " مسؤول الاتصال")]
        public string CompanyPerson { get; set; }

        [Display(Name = " الموظف")]
        public int? EmployeeId { get; set; }

        [Display(Name = " نوع المورد")]
        [Required(ErrorMessage = "برجاء ادخال نوع المورد")]
        public int SupplierCategoryId { get; set; }

        [Display(Name = " محدد التعامل مع المورد")]
        public int? TradePolicyId { get; set; }

        [Display(Name = "ايقاف")]
        [Required(ErrorMessage = "برجاء ادخال ايقاف")]
        public bool? Blocked { get; set; }

        //[Display(Name = "الحساب المسدد")]
        //[Required(ErrorMessage = "برجاء تحديد الحساب المسدد")]
        //public bool? OnBehalf { get; set; }

        [Display(Name = "الحساب")]
        public long? AccountId { get; set; }

        //[Display(Name = "حساب الدفع البديل")]
        //public long? OnBehalfAccountId { get; set; }

        [Display(Name = "السجل التجاري")]
        public string CommercialReg { get; set; }

        [Display(Name = "البطافة البريدية")]
        public string TaxReg { get; set; }

        [Display(Name = "السعر شامل ضريبة المبيعات")]
        public bool? VatIncluded { get; set; }

        [Display(Name = "طريقة الدفع")]
        public int? CreditPaymentDefId { get; set; }

        [Display(Name = "مورد دولي")]
        public bool? InternationalSupplier { get; set; }

        [Display(Name = "الأهمية")]
        public int? Periority { get; set; }

        [Display(Name = "فترة التوريد")]
        public int? SupplyPeriodDays { get; set; }

        [Display(Name = "طريقة الشحن")]
        public int ShipmentTypeId { get; set; }

        [Display(Name = "نسبة خصم قيمة")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ValueDiscount { get; set; }

        [Display(Name = " أقل قيمة يتم عليها الخصم")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinValue { get; set; }

        [Display(Name = " خصم تعجيل الدفع")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PaymentDiscount { get; set; }

        [Display(Name = " أقل مدة للحصول على خصم التعجيل")]
        public int? MinPaymentDays { get; set; }

        [Display(Name = " فترة التوصيل")]
        public int? DeliveryPeriodDays { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string SupplierCode { get; set; }


        [ForeignKey("SupplierCategoryId")]
        public SupplierCategory SupplierCategory { get; set; }

        [ForeignKey("CreditPaymentDefId")]
        public CreditPaymentDef CreditPaymentDef { get; set; }

        [ForeignKey("CountryId")]
        public Country Country { get; set; }

        [ForeignKey("CityId")]
        public City City { get; set; }

        [ForeignKey("TradePolicyId")]
        public TradePolicy TradePolicy { get; set; }

        [ForeignKey("ShipmentTypeId")]
        public ShipmentType ShipmentType { get; set; }

        [Display(Name = "يوم المطالبة")]
        [Range(typeof(int), "0", "31")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public int? SupplierClaimDay { get; set; }

        [Display(Name = "عدد الأيام")]
        public int? ClaimDaysCount { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? LastClaimDate { get; set; }

        [Display(Name = "رقم التعامل")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Target { get; set; }

        [Display(Name = "فترة السداد")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        public int? PaymentPeriod { get; set; }

        public string CompanyBranchName { get; set; }

        public int ContactPersonTypeId { get; set; }

        [ForeignKey("ContactPersonTypeId")]
        public ContactPersonTypes ContactPersonType { get; set; }

        public ICollection<SupplierContractInfo> SupplierContractInfos { get; set; }

        public bool NoWithholdingTax { get; set; }

        [Display(Name = " رقم الملف الضريبة")]
        [StringLength(30, ErrorMessage = "لا يمكن أن تتعدي 30 حرف")]
        public string VatFileNo { get; set; }

    }
}
