using System;

public class CurrencyConversionEngine : ICurrencyConverter
{
    public decimal Convert(
        decimal amount,
        string from,
        string to,
        CurrencyRate rates)
    {
        if (rates == null)
            throw new Exception("No exchange rates available");

        if (amount < 0)
            throw new Exception("Amount cannot be negative");

        if (!rates.Rates.ContainsKey(from))
            throw new Exception("Source currency not found");

        if (!rates.Rates.ContainsKey(to))
            throw new Exception("Target currency not found");

        decimal fromRate = rates.Rates[from];
        decimal toRate = rates.Rates[to];

        return amount * (toRate / fromRate);
    }
}
