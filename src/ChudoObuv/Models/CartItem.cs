using System.ComponentModel;
using ChudoObuv.Services;

namespace ChudoObuv.Models;

/// <summary>Позиция формируемого заказа.</summary>
public class CartItem : INotifyPropertyChanged
{
    private int _quantity;

    public event PropertyChangedEventHandler PropertyChanged;

    public int StockItemId { get; set; }

    public string ProductTitle { get; set; }

    public string SizeText { get; set; }

    public int MaxQuantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity
    {
        get { return _quantity; }
        set
        {
            _quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(LineTotal));
            OnPropertyChanged(nameof(LineTotalText));
        }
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

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
