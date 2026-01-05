using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Branch : BaseObject
    {
        [Display(Name = "الفرع")]
        [Required(ErrorMessage = "برجاء ادخال اسم الفرع بالعربية")]
        [Column(Order = 1)]
        public string Name_Arab { get; set; }

        [Display(Name = "الفرع بالانجليزية")]
        [Column(Order = 2)]
        public string Name_Eng { get; set; }

        [Display(Name = "نوع الفرع")]
        [Required(ErrorMessage = "برجاء تحديد نوع الفرع ")]
        [Column(Order = 3)]
        public int BranchTypeId { get; set; }

        [Display(Name = "المدينة")]
        [Required(ErrorMessage = "برجاء تحديد المدينة ")]
        [Column(Order = 4)]
        public int CityId { get; set; }

        [Display(Name = "المنطقة")]
        [Required(ErrorMessage = "برجاء تحديد المنطقة ")]
        [Column(Order = 5)]
        public int DistrictId { get; set; }

        [Display(Name = "العنوان")]
        [Column(Order = 7)]
        public string Address { get; set; }

        [Display(Name = "احداثي خط الطول")]
        [Column(Order = 8)]
        public string Long { get; set; }

        [Display(Name = "احداثي خط العرض")]
        [Column(Order = 9)]
        public string Lat { get; set; }

        [Display(Name = "رابط خريطة جوجل")]
        [Column(Order = 10)]
        public string Gmap { get; set; }

        [Display(Name = "أرقام هواتف الفرع")]
        [Column(Order = 11)]
        public string Phone { get; set; }

        [Display(Name = "البريد الالكتروني")]
        [Column(Order = 12)]
        public string Email { get; set; }

        [Display(Name = "لا يدخل في تجديد الرصيد")]

        public bool NoReplenishment { get; set; }

        [Display(Name = "عدد أيام التوصيل")]
        public int? DeliveryHour { get; set; }

        [ForeignKey("BranchTypeId")]
        public BranchType BranchType { get; set; }

        [ForeignKey("CityId")]
        public City City { get; set; }

        [ForeignKey("DistrictId")]
        public District District { get; set; }

        public long? AccountId { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string License { get; set; }

        public ICollection<BranchContractInfo> BranchContractInfos { get; set; }

        public ICollection<ClientBranch> BranchClients { get; set; }
        public ICollection<BranchStock> BranchStocks { get; set; }
        public bool Expire { get; set; }

        public int? BranchClassificationId { get; set; }

        [ForeignKey(nameof(BranchClassificationId))]
        public BranchClassification BranchClassification { get; set; }

        [ForeignKey(nameof(BaseId))]
        public int? MainBranchId { get; set; }
      
    }
}
