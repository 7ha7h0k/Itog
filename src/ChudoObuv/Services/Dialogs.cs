using System.Windows;

namespace ChudoObuv.Services;

/// <summary>Единые окна сообщений: ошибка, предупреждение, информация, подтверждение.</summary>
public static class Dialogs
{
    public static void ShowError(string message)
    {
        Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public static void ShowWarning(string message)
    {
        Show(message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    public static void ShowInfo(string message)
    {
        Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void ShowDatabaseError(Exception exception)
    {
        ShowError("Не удалось выполнить операцию с базой данных. Проверьте, что SQL Server запущен, "
            + "а строка подключения в файле appsettings.json указана верно.\n\nПодробности: " + exception.Message);
    }

    public static bool Confirm(string message)
    {
        return Show(message, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    /// <summary>Подтверждение необратимого действия (по умолчанию выбрано "Нет").</summary>
    public static bool ConfirmIrreversible(string message)
    {
        return Show(message, "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
            == MessageBoxResult.Yes;
    }

    private static MessageBoxResult Show(
        string message,
        string title,
        MessageBoxButton buttons,
        MessageBoxImage icon,
        MessageBoxResult defaultResult = MessageBoxResult.None)
    {
        Window owner = Application.Current?.MainWindow;
        if (owner != null && owner.IsLoaded)
        {
            return MessageBox.Show(owner, message, title, buttons, icon, defaultResult);
        }

        return MessageBox.Show(message, title, buttons, icon, defaultResult);
    }
}
