using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public class ReturnFromDataTableDto
    {

    }

    public class ReturnFromGetAccountAutoComplete
    {
        public decimal ACCOUNTID { get; set; }
        public string ACCOUNTNAMEA { get; set; } 
    }

    public class ReturnFromGetCustomerAutoComplete
    {
        public long BaseId { get; set; }
        public string NameArab { get; set; }
    }
}
