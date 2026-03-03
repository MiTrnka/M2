using System.ComponentModel;
using System.Globalization;

namespace kCollectMobileClient.Services.Interface;

public interface ILocalizationManager : INotifyPropertyChanged
{
    string this[string key] { get; }
    CultureInfo? CurrentCulture { get; set; }
    ImageSource LanguageFlag { get; }
    void ResetLanguagePreference() => CurrentCulture = null;
    void SetNextLanguage();
}
