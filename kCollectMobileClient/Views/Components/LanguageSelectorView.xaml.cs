using kCollectMobileClient.Services;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.Views.Components;
public partial class LanguageSelectorView: ContentView {
    public static readonly BindableProperty LocalizationManagerProperty = BindableProperty.Create(nameof(LocalizationManager), typeof(ILocalizationManager), typeof(LanguageSelectorView), default(LocalizationManager));
    public static readonly BindableProperty UserSettingsProperty = BindableProperty.Create(nameof(UserSettings), typeof(IUserSettings), typeof(LanguageSelectorView), default(IUserSettings));
    public static readonly BindableProperty SelectNextLanguageProperty = BindableProperty.Create(nameof(SelectNextLanguage), typeof(Command), typeof(LanguageSelectorView), default(Command));

    public Command SelectNextLanguage {
        get { return (Command)GetValue(SelectNextLanguageProperty); }
        set { SetValue(SelectNextLanguageProperty, value); }
    }

    public ILocalizationManager LocalizationManager {
        get { return (ILocalizationManager)GetValue(LocalizationManagerProperty); }
        set { SetValue(LocalizationManagerProperty, value); }
    }

    public IUserSettings UserSettings {
        get { return (IUserSettings)GetValue(UserSettingsProperty); }
        set { SetValue(UserSettingsProperty, value); }
    }

    public LanguageSelectorView()
    {
        InitializeComponent();
        SelectNextLanguage = new Command(() => {
            LocalizationManager.SetNextLanguage();
            UserSettings.Culture = LocalizationManager.CurrentCulture;
        });
    }
}
