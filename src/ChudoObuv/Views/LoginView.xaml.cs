using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class LoginView : UserControl, IScreen
{
    private static readonly Regex AllowedLoginPattern = new Regex(@"^[A-Za-z0-9._\-]+$");

    public LoginView()
    {
        InitializeComponent();
        DataObject.AddPastingHandler(LoginTextBox, OnLoginPasting);
    }

    public string ScreenTitle
    {
        get { return "Авторизация"; }
    }

    public void OnShown()
    {
        LoginTextBox.Text = string.Empty;
        HintText.Visibility = Visibility.Collapsed;
        LoginTextBox.Focus();
    }

    private void LoginTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        bool isValid = AllowedLoginPattern.IsMatch(e.Text);
        e.Handled = !isValid;
        HintText.Visibility = isValid ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnLoginPasting(object sender, DataObjectPastingEventArgs e)
    {
        string text = e.DataObject.GetData(DataFormats.Text) as string ?? string.Empty;
        if (!AllowedLoginPattern.IsMatch(text.Trim()))
        {
            e.CancelCommand();
            HintText.Visibility = Visibility.Visible;
        }
    }

    private void LoginTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            LogIn();
        }
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        LogIn();
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        AppSession.CurrentUser = UserAccount.CreateGuest();
        MainWindow.Instance.ResetTo(new CatalogView());
    }

    private void LogIn()
    {
        string login = LoginTextBox.Text.Trim();
        if (login.Length == 0)
        {
            Dialogs.ShowWarning("Введите логин.");
            return;
        }

        try
        {
            UserAccount user = UserRepository.FindByLogin(login);
            if (user == null)
            {
                Dialogs.ShowError("Пользователь с таким логином не найден. Проверьте логин и повторите попытку.");
                return;
            }

            AppSession.CurrentUser = user;
            MainWindow.Instance.ResetTo(new CatalogView());
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
        }
    }
}
