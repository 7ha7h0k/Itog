using System.Globalization;
using ChudoObuv.Services;

namespace ChudoObuv.Models;

public class OrderLine
{
    public int OrderItemId { get; set; }

    public int StockItemId { get; set; }

    public string ProductName { get; set; }

    public string ManufacturerName { get; set; }

    public decimal SizeValue { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string ProductTitle
    {
        get { return $"{ManufacturerName} | {ProductName}"; }
    }

    public string SizeText
    {
        get { return SizeValue.ToString("0.#", CultureInfo.GetCultureInfo("ru-RU")); }
    }

    public decimal LineTotal
    {
        get { return UnitPrice * Quantity; }
    }

    public string UnitPriceText
    {
        get { return MoneyFormatter.Format(UnitPrice); }
    }

    public string LineTotalText
    {
        get { return MoneyFormatter.Format(LineTotal); }
    }
}
