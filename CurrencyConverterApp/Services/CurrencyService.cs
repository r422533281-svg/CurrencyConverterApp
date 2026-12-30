using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyService : BaseCurrencyService
    {
        public IRateRepository Repository { get; private set; }
        public List<Tuple<string, string>> Favorites { get; private set; }

        public CurrencyService(IRateRepository repository)
        {
            Repository = repository;
            Favorites = new List<Tuple<string, string>>();
        }

        public override decimal Calculate(decimal amount, decimal rateFrom, decimal rateTo)
        {
            if (rateFrom <= 0) throw new DivideByZeroException("سعر الصرف غير صالح.");
            return amount * (rateTo / rateFrom);
        }

        public bool AddToFavorites(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrEmpty(fromCurrency) || string.IsNullOrEmpty(toCurrency)) return false;
            var pair = Tuple.Create(fromCurrency, toCurrency);

            if (!Favorites.Any(f => f.Item1 == fromCurrency && f.Item2 == toCurrency))
            {
                Favorites.Add(pair);
                return true;
            }
            return false;
        }

        public void RemoveFavorite(string fromCurrency, string toCurrency)
        {
            var item = Favorites.FirstOrDefault(f => f.Item1 == fromCurrency && f.Item2 == toCurrency);
            if (item != null) Favorites.Remove(item);
        }

        public void ClearFavorites()
        {
            Favorites.Clear();
        }

        public List<HistoryPoint> GetHistory(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            List<HistoryPoint> points = new List<HistoryPoint>();
            foreach (var entry in Repository.Archive)
            {
                if (entry.Key.Date >= fromDate.Date && entry.Key.Date <= toDate.Date)
                {
                    if (entry.Value.rates.ContainsKey(currencyCode))
                    {
                        points.Add(new HistoryPoint
                        {
                            Date = entry.Key,
                            Rate = entry.Value.rates[currencyCode]
                        });
                    }
                }
            }
            return points;
        }
    }
}
