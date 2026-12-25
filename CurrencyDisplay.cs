using System;
using System.Collections.Generic;

public class CurrencyDisplay
{
    public List<Tuple<string, string, decimal>> GetCurrencyRows(
        CurrencyRate rates)
    {
        var rows = new List<Tuple<string, string, decimal>>();

        if (rates == null)
            return rows;

        foreach (var item in rates.Rates)
        {
            rows.Add(Tuple.Create(
                item.Key,
                item.Key,
                item.Value
            ));
        }

        return rows;
    }
}
