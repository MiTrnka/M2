using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services.Interface;
using System.ComponentModel;

namespace kCollectMobileClient.Services;

public class ActualProcessNameProvider : IActualProcessNameProvider
{
    private readonly ILocalizationManager localizationManager;
    private string? customName;

    public ActualProcessNameProvider(ILocalizationManager localizationManager)
    {
        this.localizationManager = localizationManager;
        localizationManager.PropertyChanged += (_,_) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ProcessName)));
        ResetName();
    }
    public string ProcessName => customName ?? localizationManager[nameof(kCollectTranslations.Views_Menu_Item_Processes)];

    public event PropertyChangedEventHandler? PropertyChanged;

    public void ResetName()
    {
        customName = null;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ProcessName)));
    }

    public void SetName(string name)
    {
        customName = name;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ProcessName)));
    }
}
