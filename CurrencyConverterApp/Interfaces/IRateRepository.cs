using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        SortedList<DateTime, DailyRates> Archive { get; }
        void LoadInitialFiles(string folderPath);
        int ImportFiles(string[] filePaths);
        DailyRates GetLatestRates();
    }
}

