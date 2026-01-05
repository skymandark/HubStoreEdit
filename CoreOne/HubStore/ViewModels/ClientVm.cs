using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientVm
    {
        [Display(Name = "الكود")]
        public int BaseId { get; set; }

        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "الاسم بالانجليزي")]
        public string NameEng { get; set; }

        public string ClientSubCategoryName { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        public int CityId { get; set; }

        public string CityName { get; set; }


        [Display(Name = "جنسية العميل")]
        [Required(ErrorMessage = "برجاء اختيار جنسية العميل ")]
        public int ClientNationalityId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء تحديد المنطقة ")]
        public int DistrictId { get; set; }

        public string DistrictName { get; set; }


        [Display(Name = "العنوان بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Required(ErrorMessage = "برجاء تحديد العنوان ")]
        public string AddressArab { get; set; }

        [Display(Name = "العنوان بالانجليزية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string AddressEng { get; set; }

        [Display(Name = " الهاتف")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Required(ErrorMessage = "برجاء تحديد الهاتف ")]
        public string Phone { get; set; }

        [Display(Name = " الفاكس")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string Fax { get; set; }

        [Display(Name = " البريد الالكتروني")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string Email { get; set; }

        [Display(Name = "جهة التعامل")]
       // [Required(ErrorMessage = "برجاء تحديد جهة التعامل ")]
        public int? DealerId { get; set; }

        public string DealerName { get; set; }


        [Display(Name = "نوع العميل")]
        [Required(ErrorMessage = "برجاء تحديد نوع العميل ")]
        public int ClientCategoryId { get; set; }

        public string ClientCategoryName { get; set; }



        [Display(Name = "نوع العقد")]
        public int? ContractTypeId { get; set; }


        public string ContractTypeName { get; set; }


        [Display(Name = "اسم الدكتور")]
        public string DoctorName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ بداية العقد")]
        [Required(ErrorMessage = "برجاء تحديد تاريخ بداية العقد ")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime ContractStartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ نهاية العقد")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ContractEndDate { get; set; }

        [Display(Name = "حد الائتمان")]
        public decimal? CreditLimit { get; set; }

        [Display(Name = "عدد أيام المديونية")]
        public int? CreditDays { get; set; }

        [Display(Name = "أقصى قيمة للصرف في المرة")]
        public decimal? MaxDepositValue { get; set; }

        [Display(Name = "مسؤوول المبيعات")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string SalesPerson { get; set; }

        [Display(Name = "كود الموظف")]
        public int? EmployeeId { get; set; }

        [Display(Name = "رقم الحساب ببرنامج الحسابات")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "يجب ادخال رقم")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب ادخال قيمة مقبولة")]
        public long? AccountId { get; set; }

        [Display(Name = "اسم الحساب")]
        public string AccountName { get; set; }

        [Display(Name = "كود حساب الضريبة")]
        public long VatAccount { get; set; }

        [Display(Name = "حالة الايقاف")]
        public int? Suspended { get; set; }

        public string SuspendedName { get; set; }


        [Display(Name = "نسبة الخصم علي المحلي")]
        public decimal? DiscountPercentNational { get; set; }

        [Display(Name = "نسبة الخصم علي المستورد")]
        public decimal? DiscountPercentExported { get; set; }

        [Display(Name = "رقم التعامل")]
        public decimal? ClientTarget { get; set; }

        [Display(Name = "النسبة المدفوعة")]
        public decimal? PaidPercent { get; set; }

        [Display(Name = "أقصى قيمة للخصم")]
        public decimal? MaxDiscountValue { get; set; }

        [Display(Name = "نوع الخصم")]
        public int? ContractDiscountType { get; set; }

        public string ContractDiscountTypeName { get; set; }

        [Display(Name = "السعر شامل ضريبة المبيعات")]
        public bool VatIncluded { get; set; }


        [Display(Name = "رقم الترخيص")]
        public int? LicenseNumber { get; set; }


        [Display(Name = "سنة الترخيص")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? LicenseDate { get; set; }

        [Display(Name = "نوع العميل الفرعي")]
        public int? ClientSubCategoryId { get; set; }

        //[Display(Name = "ينوب")]
        //[Required(ErrorMessage = "برجاء ادخال ينوب")]
        //public bool OnBehalf { get; set; }

        //[Display(Name = "كود العميل النائب")]
        //public int? OnBehalfClientId { get; set; }

        //public string OnBehalfClientName { get; set; }


        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        [Display(Name = "خط السير")]
        public int? TrafficLineId { get; set; }
        public List<TrafficLineDto> TrafficLines { get; set; }


        //public City City { get; set; }

        //public District District { get; set; }

        //public Dealer Dealer { get; set; }

        //public ClientCategory ClientCategory { get; set; }

        //public ContractType ContractType { get; set; }

        //public ClientSuspendedDef ClientSuspendedDef { get; set; }

        //public ContractDiscountType ContractDiscountTypeDef { get; set; }

        //public Client OnBehalfClient { get; set; }



        public IEnumerable<City> CityList { get; set; }
        public IEnumerable<Dealer> DealerList { get; set; }
        public IEnumerable<ClientCategory> ClientCategoryList { get; set; }
        public IEnumerable<ContractType> ContractTypeList { get; set; }
        public IEnumerable<ClientSuspendedDef> ClientSuspendedDefList { get; set; }
        public IEnumerable<ContractDiscountType> ContractDiscountTypeList { get; set; }
        public IEnumerable<Client> ClientList { get; set; }
        public IEnumerable<District> DistrictsList { get; set; }
        public IEnumerable<ClientSubCategory> ClientSubCategoryList { get; set; }
        public IEnumerable<ClientNationality> ClientNationalities { get; set; }


        public Client Client { get; set; }
        public List<string> ClientStringList { get; set; }
    }
}
