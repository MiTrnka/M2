using System.Globalization;

namespace kCollectMobileClient.Services.Interface;


public interface IUserSettings
{
    bool JumpToNextTextBoxAfterScan { get; set; }
    bool AutomaticNextStateAfterLastScan { get; set; }
    bool AutomaticLoginIfPossible { get; set; }
    CultureInfo? Culture { get; set; }
    bool IsCultureSaved { get; }
    bool SignalRHubConnection { get; set; }

    //Task ResetSettings();
}
