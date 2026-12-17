using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class CartView : UserControl, IScreen
{
    public CartView()
    {
        InitializeComponent();
        CartGrid.ItemsSource = AppSession.Cart;
    }

    public string ScreenTitle
    {
        get { return "Оформление заказа"; }
    }

    public void OnShown()
    {
        UserAccount user = AppSession.CurrentUser;
        if (user.IsStaff)
        {
            LoadClients();
        }
        else
        {
            ClientText.Text = user.FullName;
        }

        UpdateTotals();
    }

    private void LoadClients()
    {
        ClientComboBox.Visibility = Visibility.Visible;
        ClientText.Visibility = Visibility.Collapsed;

        try
        {
            ClientComboBox.ItemsSource = UserRepository.GetAll();
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }

    private void UpdateTotals()
    {
        bool hasItems = AppSession.Cart.Count > 0;
        TotalText.Text = "Итого: " + MoneyFormatter.Format(AppSession.CartTotal);
        EmptyText.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
        ConfirmButton.IsEnabled = hasItems;
    }

    private static CartItem GetItem(object sender)
    {
        return (CartItem)((FrameworkElement)sender).DataContext;
    }

    private void DecreaseButton_Click(object sender, RoutedEventArgs e)
    {
        CartItem item = GetItem(sender);
        if (item.Quantity <= 1)
        {
            Dialogs.ShowInfo("Минимальное количество — 1 пара. Чтобы убрать позицию из заказа, нажмите «Удалить».");
            return;
        }

        item.Quantity--;
        UpdateTotals();
    }

    private void IncreaseButton_Click(object sender, RoutedEventArgs e)
    {
        CartItem item = GetItem(sender);
        if (item.Quantity >= item.MaxQuantity)
        {
            Dialogs.ShowWarning($"Больше добавить нельзя: в наличии только {item.MaxQuantity} пар этого размера.");
            return;
        }

        item.Quantity++;
        UpdateTotals();
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        CartItem item = GetItem(sender);
        if (!Dialogs.Confirm($"Удалить из заказа позицию «{item.ProductTitle}», размер {item.SizeText}?"))
        {
            return;
        }

        AppSession.Cart.Remove(item);
        UpdateTotals();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (AppSession.Cart.Count > 0
            && !Dialogs.ConfirmIrreversible("Все выбранные позиции будут удалены из заказа. Отказаться от заказа?"))
        {
            return;
        }

        AppSession.Cart.Clear();
        MainWindow.Instance.GoBack();
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        UserAccount client = AppSession.CurrentUser.IsStaff
            ? ClientComboBox.SelectedItem as UserAccount
            : AppSession.CurrentUser;

        if (client == null)
        {
            Dialogs.ShowWarning("Выберите клиента, на которого оформляется заказ.");
            return;
        }

        string question = $"Оформить заказ для клиента {client.FullName} на сумму {MoneyFormatter.Format(AppSession.CartTotal)}?";
        if (!Dialogs.Confirm(question))
        {
            return;
        }

        try
        {
            int orderId = OrderRepository.CreateOrder(client.UserId, DateTime.Today, AppSession.Cart);
            AppSession.Cart.Clear();
            Dialogs.ShowInfo($"Заказ №{orderId} успешно оформлен.");
            ReturnToStart();
        }
        catch (InsufficientStockException ex)
        {
            Dialogs.ShowWarning(ex.Message + " Уменьшите количество или удалите позицию из заказа.");
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }

    private static void ReturnToStart()
    {
        MainWindow.Instance.ResetTo(new CatalogView());
        if (AppSession.CurrentUser.IsStaff)
        {
            MainWindow.Instance.Navigate(new OrdersView());
        }
    }
}
