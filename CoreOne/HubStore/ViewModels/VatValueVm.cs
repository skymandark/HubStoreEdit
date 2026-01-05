using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public static class VatValueVm
    {
        public static decimal VatValue() {
            decimal x = 100;
            decimal y = 114;
            decimal Value = Math.Round(x / y, 2);
            return Value;
        }

    }
}
