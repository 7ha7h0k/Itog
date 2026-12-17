using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using ChudoObuv.Data;
using ChudoObuv.Services;

namespace ChudoObuv;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        CultureInfo russianCulture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentCulture = russianCulture;
        CultureInfo.DefaultThreadCurrentUICulture = russianCulture;
        Thread.CurrentThread.CurrentCulture = russianCulture;
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(russianCulture.IetfLanguageTag)));

        AppSettings.Load();
        Database.Initialize(AppSettings.Current.ConnectionString);

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        base.OnStartup(e);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Dialogs.ShowError("В работе приложения произошла непредвиденная ошибка.\n\nПодробности: " + e.Exception.Message);
        e.Handled = true;
    }
}
