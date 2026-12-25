public interface ICurrencyConverter
{
    decimal Convert(
        decimal amount,
        string from,
        string to,
        CurrencyRate rates
    );
}
