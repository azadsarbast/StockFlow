using System.Windows;

namespace StockFlow.WPF.Services;

public class LocalizationService
{
    private string _currentLanguage = "en";
    private static LocalizationService? _instance;

    public static LocalizationService Instance => _instance ??= new LocalizationService();

    public string CurrentLanguage => _currentLanguage;

    private LocalizationService()
    {
    }

    public void SetLanguage(string languageCode)
    {
        if (_currentLanguage == languageCode) return;

        _currentLanguage = languageCode;

        var dictUri = languageCode == "ar"
            ? new Uri("Resources/Strings.ar.xaml", UriKind.Relative)
            : new Uri("Resources/Strings.en.xaml", UriKind.Relative);

        var dict = new ResourceDictionary { Source = dictUri };

        var app = Application.Current;
        if (app?.Resources?.MergedDictionaries == null) return;

        var oldDict = app.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.OriginalString?.Contains("Strings.") ?? false);

        if (oldDict != null)
        {
            app.Resources.MergedDictionaries.Remove(oldDict);
        }

        app.Resources.MergedDictionaries.Add(dict);

        if (app.MainWindow != null)
        {
            app.MainWindow.FlowDirection = languageCode == "ar"
                ? FlowDirection.RightToLeft
                : FlowDirection.LeftToRight;
        }
    }

    public void ToggleLanguage()
    {
        SetLanguage(_currentLanguage == "en" ? "ar" : "en");
    }
}
