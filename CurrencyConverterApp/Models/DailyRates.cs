using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class DailyRates
    {
        public string date { get; set; }
        public string base_currency { get; set; } = "USD";
        public Dictionary<string, decimal> rates { get; set; }

        public DateTime ParsedDate => DateTime.ParseExact(date, "yyyy-MM-dd", null);
    }
}
