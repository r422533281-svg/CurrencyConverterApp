using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class JsonRateRepository : IRateRepository
    {
        public SortedList<DateTime, DailyRates> Archive { get; private set; }

        public JsonRateRepository()
        {
            Archive = new SortedList<DateTime, DailyRates>();
        }

        public void LoadInitialFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return;
            string[] files = Directory.GetFiles(folderPath, "*.json");
            ImportFiles(files);
        }

        public int ImportFiles(string[] filePaths)
        {
            int addedCount = 0;
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            foreach (string path in filePaths)
            {
                try
                {
                    string jsonText = File.ReadAllText(path);
                    var rawData = serializer.Deserialize<Dictionary<string, object>>(jsonText);

                    if (rawData == null || !rawData.ContainsKey("date") || !rawData.ContainsKey("rates"))
                        continue;

                    string dateStr = rawData["date"].ToString();
                    if (!DateTime.TryParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                        continue;

                    var ratesObj = rawData["rates"] as Dictionary<string, object>;
                    if (ratesObj == null) continue;

                    Dictionary<string, decimal> parsedRates = new Dictionary<string, decimal>();
                    bool validRates = true;

                    foreach (var kvp in ratesObj)
                    {
                        decimal val = Convert.ToDecimal(kvp.Value, CultureInfo.InvariantCulture);
                        if (val <= 0) { validRates = false; break; }
                        parsedRates[kvp.Key.ToUpper()] = val;
                    }

                    if (!validRates || !parsedRates.ContainsKey("USD") || parsedRates["USD"] != 1.0m)
                        continue;

                    DailyRates daily = new DailyRates
                    {
                        date = dateStr,
                        rates = parsedRates
                    };

                    Archive[parsedDate] = daily;
                    addedCount++;
                }
                catch
                {
                }
            }
            return addedCount;
        }

        public DailyRates GetLatestRates()
        {
            if (Archive.Count == 0) return null;
            return Archive.Values.Last();
        }
    }
}
