using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public class AutoCompleteDto
    {
        public long value { get; set; }
        public long label { get; set; }
        public string NameArab { get; set; }
        public long BaseId { get; set; }
    }

    public class AutoCompleteStringDto
    {
        public string value { get; set; }
        public string label { get; set; }
        public string NameArab { get; set; }
        public long BaseId { get; set; }
    }


    public class AutoCompleteDecimalDto
    {
        public string value { get; set; }
        public string label { get; set; }
        public string NameArab { get; set; }
        public decimal BaseId { get; set; }
    }

    public class AutoCompleteDecimalStringDto
    {
        public decimal value { get; set; }
        public decimal label { get; set; }
        public string NameArab { get; set; }
        public decimal BaseId { get; set; }
    }
}
