using System.Globalization;

namespace ChudoObuv.Services;

public static class MoneyFormatter
{
    private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

    public static string Format(decimal amount)
    {
        return amount.ToString("N2", RussianCulture) + " руб.";
    }
}
