using System;
using System.Collections.Generic;

public class CurrencyRate
{
    public DateTime Date { get; set; }

    public string BaseCurrency { get; set; }

    public Dictionary<string, decimal> Rates { get; set; }

    public CurrencyRate()
    {
        BaseCurrency = "USD";
        Rates = new Dictionary<string, decimal>();
    }
}
