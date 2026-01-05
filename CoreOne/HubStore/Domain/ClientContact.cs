using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class ClientContact : BaseObject
    {
        public int ClientId { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Required]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameEng { get; set; }

        [Display(Name = " الهاتف")]
        public string Phone { get; set; }

        [Display(Name = " الفاكس")]
        public string Fax { get; set; }

        [Display(Name = " البريد الالكتروني")]
        public string Email { get; set; }

        [ForeignKey("ClientId")]
        public Client Client { get; set; }
    }
}
