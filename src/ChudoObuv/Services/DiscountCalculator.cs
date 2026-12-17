namespace ChudoObuv.Services;

/// <summary>
/// Скидка 25% действует на модели, которые не заказывали в прошлом календарном месяце
/// относительно опорной даты.
/// </summary>
public static class DiscountCalculator
{
    public const decimal DiscountRate = 0.25m;

    /// <summary>Возвращает границы прошлого месяца: [Start, End).</summary>
    public static (DateTime Start, DateTime End) GetPreviousMonthRange(DateTime referenceDate)
    {
        DateTime firstDayOfCurrentMonth = new DateTime(referenceDate.Year, referenceDate.Month, 1);
        return (firstDayOfCurrentMonth.AddMonths(-1), firstDayOfCurrentMonth);
    }

    public static decimal CalculatePrice(decimal basePrice, bool wasOrderedInPreviousMonth)
    {
        if (wasOrderedInPreviousMonth)
        {
            return basePrice;
        }

        return Math.Round(basePrice * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero);
    }
}
