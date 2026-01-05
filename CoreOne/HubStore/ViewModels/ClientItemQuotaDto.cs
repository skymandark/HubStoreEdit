using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientItemQuotaDto
    {
        public int BaseId { get; set; }

        [Required(ErrorMessage ="من فضلك ادخل كود الصنف")]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل كود العميل")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل حد الكوتة")]
        [Range(1, Int32.MaxValue, ErrorMessage = "من فضلك ادخل قيمة اكبر من الصفر")]
        public int QuotaQuantity { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل تاريخ البداية")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل تاريخ النهاية")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل اسم الصنف")]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل اسم العميل")]
        public string ClientName { get; set; }

        public string Notes { get; set; }

        [Required(ErrorMessage = "من اختر العميل / العملاء ")]
        public string MyClients { get; set; }
        public string ClientCategoryName { get; set; }
        public string ClientSubCategoryName { get; set; }

    }
}
