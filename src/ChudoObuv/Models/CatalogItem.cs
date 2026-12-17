using System.Windows.Media;
using System.Windows.Media.Imaging;
using ChudoObuv.Services;

namespace ChudoObuv.Models;

/// <summary>Модель обуви для каталога с рассчитанной ценой и остатком.</summary>
public class CatalogItem
{
    private const int LowStockThreshold = 3;
    private const int ManyStockThreshold = 5;

    private static readonly Brush LowStockBrush = CreateLowStockBrush();

    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Description { get; set; }

    public string Composition { get; set; }

    public string CategoryName { get; set; }

    public string SubcategoryName { get; set; }

    public string ManufacturerName { get; set; }

    public decimal BasePrice { get; set; }

    public decimal FinalPrice { get; set; }

    public int TotalQuantity { get; set; }

    public string ImageFileName { get; set; }

    public string Title
    {
        get { return $"{ManufacturerName} | {ProductName}"; }
    }

    public string CategoryText
    {
        get { return $"Категория: {CategoryName}"; }
    }

    public string QuantityText
    {
        get { return "Количество: " + (TotalQuantity > ManyStockThreshold ? "много" : "мало"); }
    }

    public string CompositionText
    {
        get { return $"Состав: {Composition}"; }
    }

    public string PriceText
    {
        get { return MoneyFormatter.Format(FinalPrice); }
    }

    public bool HasDiscount
    {
        get { return FinalPrice < BasePrice; }
    }

    public Brush RowBackground
    {
        get { return TotalQuantity <= LowStockThreshold ? LowStockBrush : Brushes.White; }
    }

    public BitmapImage Image
    {
        get { return ImageLoader.Load(ImageFileName); }
    }

    public bool MatchesSearch(string searchText)
    {
        return ProductName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
            || Description.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
    }

    private static Brush CreateLowStockBrush()
    {
        SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(0xFF, 0x80, 0x80));
        brush.Freeze();
        return brush;
    }
}
