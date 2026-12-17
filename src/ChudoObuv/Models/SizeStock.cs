using System.Globalization;

namespace ChudoObuv.Models;

/// <summary>Товарная позиция: размер модели и доступное количество.</summary>
public class SizeStock
{
    public int StockItemId { get; set; }

    public decimal SizeValue { get; set; }

    public int Quantity { get; set; }

    public string SizeText
    {
        get { return SizeValue.ToString("0.#", CultureInfo.GetCultureInfo("ru-RU")); }
    }

    public string DisplayText
    {
        get { return $"{SizeText} (в наличии: {Quantity})"; }
    }
}
