using System.Collections.ObjectModel;
using ChudoObuv.Models;

namespace ChudoObuv.Services;

/// <summary>Текущий пользователь и формируемый им заказ (корзина).</summary>
public static class AppSession
{
    public static UserAccount CurrentUser { get; set; }

    public static ObservableCollection<CartItem> Cart { get; } = new ObservableCollection<CartItem>();

    public static decimal CartTotal
    {
        get { return Cart.Sum(item => item.LineTotal); }
    }

    public static int GetCartQuantity(int stockItemId)
    {
        CartItem item = Cart.FirstOrDefault(cartItem => cartItem.StockItemId == stockItemId);
        return item == null ? 0 : item.Quantity;
    }

    public static void AddToCart(CatalogItem product, SizeStock size, int quantity)
    {
        CartItem existing = Cart.FirstOrDefault(cartItem => cartItem.StockItemId == size.StockItemId);
        if (existing != null)
        {
            existing.Quantity += quantity;
            existing.MaxQuantity = size.Quantity;
            return;
        }

        Cart.Add(new CartItem
        {
            StockItemId = size.StockItemId,
            ProductTitle = product.Title,
            SizeText = size.SizeText,
            MaxQuantity = size.Quantity,
            UnitPrice = product.FinalPrice,
            Quantity = quantity
        });
    }
}
