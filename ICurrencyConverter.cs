public interface ICurrencyConverter
{
    decimal Convert(
        decimal amount,
        string for,
        string to,
        CurrencyRate ratest
    );
}
