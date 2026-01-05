using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class SellOrderBonusLevelsDto
    {
        public int BaseId { get; set; }

        [Required(ErrorMessage = "برجاء إدخال اسم الصنف")]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "برجاء إدخال كود الصنف")]
        public int ItemId { get; set; }


        [Required(ErrorMessage = "برجاء إدخال تاريخ البداية")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }


        [Required(ErrorMessage = "برجاء إدخال تاريخ النهاية")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        [Required(ErrorMessage = "برجاء إدخال الكمية")]
        [Range(1, Int32.MaxValue, ErrorMessage = "من فضلك ادخل قيمة اكبر من الصفر")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "برجاء إدخال الكمية البونص")]
        [Range(1, Int32.MaxValue, ErrorMessage = "من فضلك ادخل قيمة اكبر من الصفر")]
        public int BonusQuantity { get; set; }

        public string Notes { get; set; }

        public List<SellOrderBonusLevelsDto> sellOrderBonusLevels { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }
    }


}
