using System.IO;
using System.Windows.Media.Imaging;

namespace ChudoObuv.Services;

/// <summary>Загрузка изображений моделей из папки Images; при отсутствии файла - заглушка.</summary>
public static class ImageLoader
{
    private static readonly Dictionary<string, BitmapImage> Cache = new Dictionary<string, BitmapImage>();

    private static BitmapImage _placeholder;

    public static BitmapImage Load(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return GetPlaceholder();
        }

        if (Cache.TryGetValue(fileName, out BitmapImage cached))
        {
            return cached;
        }

        string path = Path.Combine(AppContext.BaseDirectory, "Images", fileName);
        BitmapImage image = File.Exists(path) ? TryLoadFile(path) : null;
        image ??= GetPlaceholder();
        Cache[fileName] = image;
        return image;
    }

    private static BitmapImage TryLoadFile(string path)
    {
        try
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 400;
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static BitmapImage GetPlaceholder()
    {
        if (_placeholder == null)
        {
            BitmapImage image = new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
            image.Freeze();
            _placeholder = image;
        }

        return _placeholder;
    }
}
