using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Client : BaseObject
    {
        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 1)]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "الاسم بالانجليزي")]
        [Column(Order = 2)]
        public string NameEng { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        [Column(Order = 3)]
        public int CityId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء تحديد المنطقة ")]
        [Column(Order = 4)]
        public int DistrictId { get; set; }

        [Display(Name = "العنوان بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 5)]
        public string AddressArab { get; set; }

        [Display(Name = "العنوان بالانجليزية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 6)]
        public string AddressEng { get; set; }

        [Display(Name = " الهاتف")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 7)]
        public string Phone { get; set; }

        [Display(Name = " الفاكس")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 8)]
        public string Fax { get; set; }

        [Display(Name = " البريد الالكتروني")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 9)]
        public string Email { get; set; }

        [Display(Name = "جهة التعامل")]
       // [Required(ErrorMessage = "برجاء تحديد جهة التعامل ")]
        [Column(Order = 10)]
        public int? DealerId { get; set; }

        [Display(Name = "نوع العميل")]
        [Required(ErrorMessage = "برجاء تحديد نوع العميل ")]
        [Column(Order = 11)]
        public int ClientCategoryId { get; set; }

        [Display(Name = "نوع العقد")]
        [Column(Order = 12)]
        public int? ContractTypeId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ بداية العقد")]
        [Required(ErrorMessage = "برجاء تحديد تاريخ بداية العقد ")]
        [Column(Order = 13, TypeName = "Date")]
        public DateTime ContractStartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ نهاية العقد")]
        [Column(Order = 14, TypeName = "Date")]
        public DateTime? ContractEndDate { get; set; }

        [Display(Name = "حد الائتمان")]
        [Column(Order = 15, TypeName = "decimal(18,2)")]
        public decimal? CreditLimit { get; set; }

        [Display(Name = "عدد أيام المديونية")]
        [Column(Order = 16)]
        public int? CreditDays { get; set; }

        [Display(Name = "أقصى قيمة للصرف في المرة")]
        [Column(Order = 17, TypeName = "decimal(18,2)")]
        public decimal? MaxDepositValue { get; set; }

        [Display(Name = "مسؤوول المبيعات")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 18)]
        public string SalesPerson { get; set; }

        [Display(Name = "كود الموظف")]
        [Column(Order = 19)]
        public int? EmployeeId { get; set; }

        [Display(Name = "كود الحساب")]
        [Column(Order = 20)]
        public long? AccountId { get; set; }

        [Display(Name = "كود حساب الضريبة")]
        [Column(Order = 21)]
        public long VatAccount { get; set; }

        [Display(Name = "حالة الايقاف")]
        [Column(Order = 22)]
        public int? Suspended { get; set; }

        [Display(Name = "نسبة الخصم علي المحلي")]
        [Column(Order = 23, TypeName = "decimal(18,2)")]
        public decimal? DiscountPercentNational { get; set; }

        [Display(Name = "نسبة الخصم علي المستورد")]
        [Column(Order = 24, TypeName = "decimal(18,2)")]
        public decimal? DiscountPercentExported { get; set; }

        [Display(Name = "رقم التعامل")]
        [Column(Order = 25, TypeName = "decimal(18,2)")]
        public decimal? ClientTarget { get; set; }

        [Display(Name = "النسبة المدفوعة")]
        [Column(Order = 26, TypeName = "decimal(18,2)")]
        public decimal? PaidPercent { get; set; }

        [Display(Name = "أقصى قيمة للخصم")]
        [Column(Order = 27, TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountValue { get; set; }

        [Display(Name = "نوع الخصم")]
        [Column(Order = 28)]
        public int? ContractDiscountType { get; set; }

        [Display(Name = "السعر شامل ضريبة المبيعات")]
        [Column(Order = 29)]
        public bool VatIncluded { get; set; }

        [Display(Name = "رقم الترخيص")]
        public int? LicenseNumber { get; set; }


        [Display(Name = "سنة الترخيص")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? LicenseDate { get; set; }


        [Display(Name = "اسم الدكتور")]
        public string DoctorName { get; set; }

        [Display(Name = "نوع العميل الفرعي")]
        public int? ClientSubCategoryId { get; set; }


        [Display(Name = "خط السير")]
        public int? TrafficLineId { get; set; }


        public int ClientNationalityId { get; set; }

        //[Display(Name = "ينوب")]
        //[Column(Order = 28)]
        //[Required(ErrorMessage = "برجاء ادخال ينوب")]
        //public bool OnBehalf { get; set; }

        //[Display(Name = "كود العميل النائب")]
        //[Column(Order = 29)]
        //public int? OnBehalfClientId { get; set; }

        [ForeignKey(nameof(TrafficLineId))]
        public TrafficLine TrafficLine { get; set; }


        [ForeignKey("CityId")]
        public City City { get; set; }

        [ForeignKey("DistrictId")]
        public District District { get; set; }

        [ForeignKey("DealerId")]
        public Dealer Dealer { get; set; }

        [ForeignKey("ClientCategoryId")]
        public ClientCategory ClientCategory { get; set; }

        [ForeignKey("ContractTypeId")]
        public ContractType ContractType { get; set; }

        [ForeignKey("Suspended")]
        public ClientSuspendedDef ClientSuspendedDef { get; set; }

        [ForeignKey("ContractDiscountType")]
        public ContractDiscountType ContractDiscountTypeDef { get; set; }

        [ForeignKey(nameof(ClientSubCategoryId))]
        public ClientSubCategory ClientSubCategory { get; set; }


        [ForeignKey(nameof(ClientNationalityId))]
        public ClientNationality ClientNationality { get; set; }

        //[ForeignKey("OnBehalfClientId")]
        //public Client OnBehalfClient { get; set; }

        public ICollection<ClientBranch> ClientBranches { get; set; }
        public ICollection<ClientContact> ClientContacts { get; set; }
    }
}
