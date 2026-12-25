using System;

public class CurrencyValidator
{
    public bool IsValidAmount(decimal amount)
    {
        return amount >= 0;
    }

    public bool IsValidCurrency(CurrencyRate rates, string currency)
    {
        return rates != null &&
               rates.Rates.ContainsKey(currency);
    }

    public bool IsValidDate(DateTime date)
    {
        return date <= DateTime.Today;
    }
}
