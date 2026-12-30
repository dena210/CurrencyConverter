using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

public class CurrencyService
{
    private SortedList<DateTime, CurrencyRate> archive;

    public CurrencyService()
    {
        archive = new SortedList<DateTime, CurrencyRate>();
    }

    public void LoadFromJson(string json)
    {
        using (JsonDocument doc = JsonDocument.Parse(json))
        {
            string dateText = doc.RootElement
                .GetProperty("date").GetString();

            DateTime date = DateTime.ParseExact(
                data text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            string baseCurrency = doc.RootElement
                .GetProperty("base").GetString();

            if (baseCurrency != "USD")
                throw new Exception("Invalid base currency");

            CurrencyRate data = new CurrencyRate();
            data.Date = date;
            data.BaseCurrency = baseCurrency;

            JsonElement rates = doc.RootElement.GetProperty("rates");

            foreach (JsonProperty item in rates.EnumerateObject())
            {
                decimal price = item.Value.GetDecimal();

                if (price <= 0)
                    throw new Exception("Invalid currency price");

                data.Rates.Add(item.Name, price);
            }

            if (!data.Rates.ContainsKey("USD") ||
                data.Rates["USD"] != 1m)
                throw new Exception("USD rate must equal 1");

            archive[date] = data;
        }
    }

    public int GetArchiveCount()
    {
        return archive.Count;
    }

    public List<DateTime> GetAvailableDates()
    {
        return new List<DateTime>(archive.Keys);
    }

    public CurrencyRate GetRates(DateTime date)
    {
        if (archive.ContainsKey(date))
            return archive[date];

        return null;
    }
}
