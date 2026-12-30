using System;

namespace CurrencyConverterApp.Models
{
    public class HistoryPoint
    {
        public DateTime Date { get; set; }
        public string DateLabel => Date.ToString("dd-MM");
        public decimal Rate { get; set; }
    }
}

