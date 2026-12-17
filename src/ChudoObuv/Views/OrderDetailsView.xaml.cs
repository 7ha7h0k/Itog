using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class OrderDetailsView : UserControl, IScreen
{
    private readonly OrderSummary _order;

    public OrderDetailsView(OrderSummary order)
    {
        InitializeComponent();
        _order = order;

        OrderText.Text = $"Заказ №{order.OrderId}";
        ClientText.Text = $"Клиент: {order.ClientFullName}";
        DateText.Text = order.OrderDate.ToString("dd.MM.yyyy");

        bool isAdministrator = AppSession.CurrentUser.IsAdministrator;
        DateText.Visibility = isAdministrator ? Visibility.Collapsed : Visibility.Visible;
        OrderDatePicker.Visibility = isAdministrator ? Visibility.Visible : Visibility.Collapsed;
        SaveDateButton.Visibility = isAdministrator ? Visibility.Visible : Visibility.Collapsed;
        DeleteLineButton.Visibility = isAdministrator ? Visibility.Visible : Visibility.Collapsed;

        OrderDatePicker.DisplayDateStart = new DateTime(2000, 1, 1);
        OrderDatePicker.DisplayDateEnd = DateTime.Today;
        OrderDatePicker.SelectedDate = order.OrderDate;
    }

    public string ScreenTitle
    {
        get { return "Состав заказа"; }
    }

    public void OnShown()
    {
        LoadLines();
    }

    private void LoadLines()
    {
        try
        {
            List<OrderLine> lines = OrderRepository.GetOrderLines(_order.OrderId);
            LinesGrid.ItemsSource = lines;
            TotalText.Text = "Итого: " + MoneyFormatter.Format(lines.Sum(line => line.LineTotal));
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }

    private void SaveDateButton_Click(object sender, RoutedEventArgs e)
    {
        DateTime? selected = OrderDatePicker.SelectedDate;
        if (selected == null)
        {
            Dialogs.ShowWarning("Укажите корректную дату заказа в формате дд.мм.гггг.");
            return;
        }

        if (selected.Value.Date > DateTime.Today)
        {
            Dialogs.ShowWarning("Дата заказа не может быть позже сегодняшней.");
            return;
        }

        try
        {
            OrderRepository.UpdateOrderDate(_order.OrderId, selected.Value.Date);
            _order.OrderDate = selected.Value.Date;
            Dialogs.ShowInfo("Дата заказа сохранена.");
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }

    private void DeleteLineButton_Click(object sender, RoutedEventArgs e)
    {
        if (LinesGrid.SelectedItem is not OrderLine line)
        {
            Dialogs.ShowWarning("Выберите позицию заказа в списке.");
            return;
        }

        bool isLastLine = LinesGrid.Items.Count == 1;
        string question = isLastLine
            ? "Это последняя позиция заказа. При её удалении будет удалён весь заказ, а товар вернётся на склад. Продолжить?"
            : $"Позиция «{line.ProductTitle}», размер {line.SizeText}, будет удалена, а товар вернётся на склад. Продолжить?";
        if (!Dialogs.ConfirmIrreversible(question))
        {
            return;
        }

        try
        {
            if (isLastLine)
            {
                OrderRepository.DeleteOrder(_order.OrderId);
                MainWindow.Instance.GoBack();
                return;
            }

            OrderRepository.DeleteOrderItem(line.OrderItemId);
            LoadLines();
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }
}
