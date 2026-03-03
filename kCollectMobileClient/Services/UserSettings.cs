using kCollectMobileClient.Services.Interface;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace kCollectMobileClient.Services;

public class UserSettings : IUserSettings, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly IUserLoginData? userLoginData;

    public UserSettings(IUserLoginData? userLoginData)
    {
        this.userLoginData = userLoginData;
    }

    public bool JumpToNextTextBoxAfterScan
    {
        get => GetValue(nameof(JumpToNextTextBoxAfterScan), true);
        set => SetValue(nameof(JumpToNextTextBoxAfterScan), value);
    }
    public bool AutomaticNextStateAfterLastScan
    {
        get => GetValue(nameof(AutomaticNextStateAfterLastScan), true);
        set => SetValue(nameof(AutomaticNextStateAfterLastScan), value);
    }
    public bool AutomaticLoginIfPossible
    {
        get => GetValue(nameof(AutomaticLoginIfPossible), true);
        set => SetValue(nameof(AutomaticLoginIfPossible), value);
    }
    public CultureInfo? Culture {
        get => GetValue(nameof(Culture), CultureInfo.CurrentCulture);
        set => SetValue(nameof(Culture), value);
    }

    public bool SignalRHubConnection
    {
        get => GetValue(nameof(SignalRHubConnection), true);
        set => SetValue(nameof(SignalRHubConnection), value);
    }

    public bool IsCultureSaved => Preferences.ContainsKey(GetUserSpecificKey(nameof(Culture)));


    //public async Task ResetSettings()
    //{
    //    Application.Current.Properties.Clear();
    //    await Application.Current.SavePropertiesAsync();
    //}

    private string GetUserSpecificKey(string key) =>
        $"{userLoginData?.UserName ?? string.Empty}/{key}";

    private T GetValue<T>(string key, T defaultValue)
    {
        key = GetUserSpecificKey(key);
        if (!Preferences.ContainsKey(key)) return defaultValue;
        return JsonConvert.DeserializeObject<T>(Preferences.Get(key, string.Empty)) ?? defaultValue;
    }

    private CultureInfo GetValue(string key, CultureInfo defaultValue){
        key = GetUserSpecificKey(key);
        if (!Preferences.ContainsKey(key)) return defaultValue;
        return new CultureInfo(Preferences.Get(key, defaultValue.LCID));
    }

    private void SetValue<T>(string key, T value, [CallerMemberName] string propertyName = null!)
    {
        key = GetUserSpecificKey(key);
        Preferences.Set(key, JsonConvert.SerializeObject(value));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void SetValue(string key, CultureInfo? value, [CallerMemberName] string propertyName = null!) {
        key = GetUserSpecificKey(key);
        if (value is null) {
            Preferences.Remove(key);
        }
        else {
            Preferences.Set(key, value?.LCID ?? CultureInfo.CurrentCulture.LCID);
        }
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
