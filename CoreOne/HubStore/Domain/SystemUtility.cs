using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SystemUtility : BaseObject
    {
        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string UtilityText { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]

        public string UtilityValue { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]

        public string CompanyName { get; set; }

        public byte[] CompanyLogo { get; set; }

    }
}
