using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class ProductView : UserControl, IScreen
{
    private static readonly Regex DigitsOnly = new Regex(@"^[0-9]+$");

    private readonly CatalogItem _product;

    private List<SizeStock> _sizes = new List<SizeStock>();

    public ProductView(CatalogItem product)
    {
        InitializeComponent();
        _product = product;

        ProductImage.Source = product.Image;
        ManufacturerText.Text = $"Производство: {product.ManufacturerName}";
        NameText.Text = product.ProductName;
        CategoryText.Text = $"Категория: {product.CategoryName} / {product.SubcategoryName}";
        PriceText.Text = product.PriceText;
        CompositionText.Text = $"Состав: {product.Composition}";
        DescriptionText.Text = $"Описание: {product.Description}";
        OrderPanel.Visibility = AppSession.CurrentUser.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        DataObject.AddPastingHandler(QuantityTextBox, OnQuantityPasting);
    }

    public string ScreenTitle
    {
        get { return "Информация о товаре"; }
    }

    public void OnShown()
    {
        try
        {
            _sizes = CatalogRepository.GetSizes(_product.ProductId);
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
            _sizes = new List<SizeStock>();
        }

        List<SizeStock> available = _sizes.Where(size => size.Quantity > 0).ToList();
        SizeRangeText.Text = "Размерный ряд: " + (_sizes.Count > 0 ? string.Join(", ", _sizes.Select(s => s.SizeText)) : "—");
        AvailableSizesText.Text = "Доступные для заказа размеры: "
            + (available.Count > 0 ? string.Join(", ", available.Select(s => s.SizeText)) : "нет в наличии");

        SizeComboBox.ItemsSource = available;
        SizeComboBox.SelectedIndex = available.Count > 0 ? 0 : -1;
        SizeComboBox.IsEnabled = available.Count > 0;
    }

    private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !DigitsOnly.IsMatch(e.Text);
    }

    private void OnQuantityPasting(object sender, DataObjectPastingEventArgs e)
    {
        string text = e.DataObject.GetData(DataFormats.Text) as string ?? string.Empty;
        if (!DigitsOnly.IsMatch(text.Trim()))
        {
            e.CancelCommand();
        }
    }

    private void DecreaseButton_Click(object sender, RoutedEventArgs e)
    {
        int quantity = ReadQuantity();
        QuantityTextBox.Text = Math.Max(1, quantity - 1).ToString();
    }

    private void IncreaseButton_Click(object sender, RoutedEventArgs e)
    {
        int quantity = ReadQuantity();
        QuantityTextBox.Text = Math.Min(999, quantity + 1).ToString();
    }

    private int ReadQuantity()
    {
        return int.TryParse(QuantityTextBox.Text, out int quantity) && quantity > 0 ? quantity : 1;
    }

    private void AddToCartButton_Click(object sender, RoutedEventArgs e)
    {
        if (SizeComboBox.SelectedItem is not SizeStock size)
        {
            Dialogs.ShowWarning("Выберите размер обуви. Если доступных размеров нет, товар временно недоступен для заказа.");
            return;
        }

        if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 1)
        {
            Dialogs.ShowWarning("Количество должно быть целым числом не меньше 1.");
            return;
        }

        int remaining = size.Quantity - AppSession.GetCartQuantity(size.StockItemId);
        if (quantity > remaining)
        {
            Dialogs.ShowWarning(remaining > 0
                ? $"Для размера {size.SizeText} можно добавить не более {remaining} пар. Уменьшите количество."
                : $"Все доступные пары размера {size.SizeText} уже добавлены в ваш заказ.");
            return;
        }

        AppSession.AddToCart(_product, size, quantity);
        Dialogs.ShowInfo($"Товар добавлен в заказ: {_product.ProductName}, размер {size.SizeText}, количество {quantity}.");
        MainWindow.Instance.GoBack();
    }
}
