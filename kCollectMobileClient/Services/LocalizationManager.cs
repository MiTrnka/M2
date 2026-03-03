using System.ComponentModel;
using System.Globalization;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.Services;

public class LocalizationManager : ILocalizationManager {
    private CultureInfo? currentCulture;
    private readonly List<CultureInfo> languages;

    public LocalizationManager(CultureInfo? culture) {
        languages = new List<CultureInfo> {
            new CultureInfo("cs"),
            new CultureInfo("sk"),
            new CultureInfo("en"),
        };
        CurrentCulture = culture;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public CultureInfo? CurrentCulture {
        get => currentCulture;
        set {
            currentCulture = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LanguageFlag)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }

    public ImageSource LanguageFlag => ImageSource.FromFile($"flag_{(CurrentCulture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName}");

    public string this[string key] => Resources.Translations.kCollectTranslations.ResourceManager.GetString(key, CurrentCulture ?? CultureInfo.CurrentUICulture) ?? string.Empty;

    public void SetNextLanguage() {
        var current = 
            languages.FirstOrDefault(l => l.Name == CurrentCulture?.Name)
            ?? languages.FirstOrDefault(l => l.TwoLetterISOLanguageName == CurrentCulture?.TwoLetterISOLanguageName);
        var index = 0;
        if (current != null) {
            index = languages.IndexOf(current);
            index = (index + 1) % languages.Count;
        }
        CurrentCulture = languages[index];
    }
}