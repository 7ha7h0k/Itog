using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Services;
using ChudoObuv.Views;

namespace ChudoObuv;

public partial class MainWindow : Window
{
    private const string AppName = "Чудо Обувь";

    private readonly Stack<UserControl> _history = new Stack<UserControl>();

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;
        ShowScreen(new LoginView());
    }

    public static MainWindow Instance { get; private set; }

    /// <summary>Переход на новый экран с возможностью вернуться назад.</summary>
    public void Navigate(UserControl screen)
    {
        if (ScreenHost.Content is UserControl current)
        {
            _history.Push(current);
        }

        ShowScreen(screen);
    }

    public void GoBack()
    {
        if (_history.Count == 0)
        {
            return;
        }

        ShowScreen(_history.Pop());
    }

    /// <summary>Переход на экран с очисткой истории.</summary>
    public void ResetTo(UserControl screen)
    {
        _history.Clear();
        ShowScreen(screen);
    }

    private void ShowScreen(UserControl screen)
    {
        ScreenHost.Content = screen;
        if (screen is IScreen titled)
        {
            TitleText.Text = titled.ScreenTitle;
            Title = $"{AppName} — {titled.ScreenTitle}";
            titled.OnShown();
        }

        UpdateHeader();
    }

    private void UpdateHeader()
    {
        BackButton.Visibility = _history.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

        bool isLoggedIn = AppSession.CurrentUser != null;
        UserText.Text = isLoggedIn ? AppSession.CurrentUser.FullName : string.Empty;
        LogoutButton.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        LogoutButton.Content = isLoggedIn && AppSession.CurrentUser.IsGuest ? "Войти" : "Выйти";
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        GoBack();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        if (AppSession.Cart.Count > 0
            && !Dialogs.Confirm("В заказе есть выбранные товары. При выходе они будут удалены. Продолжить?"))
        {
            return;
        }

        AppSession.Cart.Clear();
        AppSession.CurrentUser = null;
        ResetTo(new LoginView());
    }
}
