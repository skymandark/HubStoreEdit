using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Menu
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key,Column(Order = 0)]
        [Display(Name = "الكود")]
        public int BaseId { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string MenuUrl { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string MenuName { get; set; }

        public int? MainMenu { get; set; }
        public int? Section { get; set; }
        public bool? Show { get; set; }
        public int? ApplicationId { get; set; }
        public int? MenuOrder { get; set; }
        public bool IsFavorite { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        public string Icon { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        public string HeaderName { get; set; }

    }
}
