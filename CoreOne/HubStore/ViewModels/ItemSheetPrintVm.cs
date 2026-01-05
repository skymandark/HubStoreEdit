using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemSheetPrintVm
    {
        public IEnumerable<ItemTransactionVM> DetailedList { get; set; }
        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
    }
}
