using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Currencyexch
{
    internal class Currencyexchange
    {
        private const double usdrate = 1.7; 
        private const double eurrate = 1.95;
        private const double tryrate = 0.11;
        public static double ConvertToLocalCurrency(string currencyCode, double amount)
        {
            return currencyCode.ToUpper() switch
            {
                "USD" => amount * usdrate,
                "EUR" => amount * eurrate,
                "TRY" => amount * tryrate,
                _ => throw new ArgumentException("Unsupported currency code.")
            };
        }
    }
}
