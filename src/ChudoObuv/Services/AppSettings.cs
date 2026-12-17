using System.Globalization;
using System.IO;
using System.Text.Json;

namespace ChudoObuv.Services;

/// <summary>Настройки приложения из файла appsettings.json рядом с exe.</summary>
public class AppSettings
{
    private const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=ChudoObuv;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

    public static AppSettings Current { get; private set; } = new AppSettings();

    public string ConnectionString { get; set; } = DefaultConnectionString;

    /// <summary>
    /// Дата, от которой считается "прошлый месяц" для скидки. Пустое значение - сегодняшняя дата.
    /// </summary>
    public string DiscountReferenceDate { get; set; } = string.Empty;

    public static void Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            AppSettings loaded = JsonSerializer.Deserialize<AppSettings>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (loaded != null && !string.IsNullOrWhiteSpace(loaded.ConnectionString))
            {
                Current = loaded;
            }
        }
        catch (JsonException)
        {
            Dialogs.ShowWarning("Файл appsettings.json повреждён. Используются настройки по умолчанию.");
        }
    }

    public DateTime GetDiscountReferenceDate()
    {
        bool parsed = DateTime.TryParse(
            DiscountReferenceDate,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date);
        return parsed ? date.Date : DateTime.Today;
    }
}
