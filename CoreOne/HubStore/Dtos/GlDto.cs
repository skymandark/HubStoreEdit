using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public class GlDto
    {

    }
    public class PaymentTypeGlDto
    {
        public int Id { get; set; }
        public string NameArab { get; set; }
        public string NameEnglish { get; set; }
    }

    public class SectionTypeGlDto
    {
        public int Id { get; set; }
        public string NameArab { get; set; }
        public string NameEnglish { get; set; }
    }

    public class ComposeGlAccountId
    {
        public string AccountId { get; set; }
        public string MainAccountId { get; set; }
    }

    public class GlSysAccount
    {
        public int SERIAL { get; set; }
        public string ACCOUNTNAMEA { get; set; }
        public string ACCOUNTNAMEE { get; set; }
        public decimal ACCOUNTID { get; set; }
    }
}
