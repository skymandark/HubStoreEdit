using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "اسم المستخدم")]
        public string Email { get; set; }


        [Required, DataType(DataType.Password)]
        [Display(Name = "كلمة السر")]
        public string Password { get; set; }

        //[Display(Name = "تذكرني؟")]
        //public bool IsPopup { get; set; }
    }
}
