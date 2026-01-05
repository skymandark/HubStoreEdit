using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ApplicationSettingValue : BaseObject
    {
        [Display(Name = "اسم الخاصية")]
        public int FlagDetailId { get; set; }

        [ForeignKey("FlagDetailId")]
        [Display(Name = "اسم الخاصية")]
        public ApplicationSettingDetail ApplicationSettingDetail { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "القيمة")]
        public string FlagValue { get; set; }
    }
}
