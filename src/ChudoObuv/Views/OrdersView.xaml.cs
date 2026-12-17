using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class OrdersView : UserControl, IScreen
{
    public OrdersView()
    {
        InitializeComponent();
    }

    public string ScreenTitle
    {
        get { return "Заказы"; }
    }

    public void OnShown()
    {
        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            List<OrderSummary> orders = OrderRepository.GetOrders();
            OrdersGrid.ItemsSource = orders;
            EmptyText.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }

    private OrderSummary GetSelectedOrder()
    {
        if (OrdersGrid.SelectedItem is OrderSummary order)
        {
            return order;
        }

        Dialogs.ShowWarning("Выберите заказ в списке.");
        return null;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        MainWindow.Instance.Navigate(new CatalogView());
    }

    private void DetailsButton_Click(object sender, RoutedEventArgs e)
    {
        OrderSummary order = GetSelectedOrder();
        if (order != null)
        {
            MainWindow.Instance.Navigate(new OrderDetailsView(order));
        }
    }

    private void OrdersGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (OrdersGrid.SelectedItem is OrderSummary order)
        {
            MainWindow.Instance.Navigate(new OrderDetailsView(order));
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        OrderSummary order = GetSelectedOrder();
        if (order == null)
        {
            return;
        }

        string question = $"Заказ №{order.OrderId} будет удалён безвозвратно, а товары вернутся на склад. Продолжить?";
        if (!Dialogs.ConfirmIrreversible(question))
        {
            return;
        }

        try
        {
            OrderRepository.DeleteOrder(order.OrderId);
            LoadOrders();
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }
}
