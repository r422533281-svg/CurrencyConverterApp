using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    public abstract class BaseCurrencyService
    {
        protected readonly Dictionary<string, string> CurrencyNames = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" }, { "ILS", "شيكل" }, { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" }, { "SAR", "ريال سعودي" }, { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" }, { "QAR", "ريال قطري" }, { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" }, { "TRY", "ليرة تركية" }
        };

        public string GetArabicName(string code)
        {
            return CurrencyNames.ContainsKey(code) ? CurrencyNames[code] : code;
        }

        public abstract decimal Calculate(decimal amount, decimal rateFrom, decimal rateTo);
    }
}

