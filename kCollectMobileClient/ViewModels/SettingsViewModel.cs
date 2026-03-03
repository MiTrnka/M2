using CommunityToolkit.Maui.Alerts;
using kCollectMobileClient.Common;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;

namespace kCollectMobileClient.ViewModels;

public class SettingsViewModel : ViewModelBase {
    private readonly IDataService dataService;
    private readonly SignalRService signalRService;
    private IUserSettings userSettings = null!;  // it is set property property setter

    public bool JumpToNextTextBoxAfterScan {
        get => userSettings.JumpToNextTextBoxAfterScan;
        set {
            userSettings.JumpToNextTextBoxAfterScan = value;
            RaisePropertyChanged();
        }
    }

    public bool AutomaticNextStateAfterLastScan {
        get => userSettings.AutomaticNextStateAfterLastScan;
        set {
            userSettings.AutomaticNextStateAfterLastScan = value;
            RaisePropertyChanged();
        }
    }

    public bool AutomaticLoginIfPossible {
        get => userSettings.AutomaticLoginIfPossible;
        set {
            userSettings.AutomaticLoginIfPossible = value;
            RaisePropertyChanged();
        }
    }

    public IUserSettings UserSettings {
        get => userSettings;
        set {
            userSettings = value;
            RaisePropertyChanged();
        }
    }

    public bool SignalRHubConnection
    {
        get => userSettings.SignalRHubConnection;
        set
        {
            userSettings.SignalRHubConnection = value;
            if (value) _ = signalRService.StartAsync();
            else _ = signalRService.StopAsync();
            RaisePropertyChanged();
        }
    }

    public Command PruneDB { get; private set; }
    public Command BackPressCommand { get; set; }

    public SettingsViewModel(
        IDataService dataService,
        IUserSettings userSettings,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        IUserLoginData userLoginData,
        IParameterStorage parameterStorage,
        SignalRService signalRService,
        ILogger<SettingsViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService) {
        this.dataService = dataService;
        this.UserSettings = userSettings;
        this.signalRService = signalRService;
        PruneDB = GetCatchDelegateCommand(async () => {
            var confirm = await Shell.Current.DisplayAlert(
                    LocalizationManager[nameof(kCollectTranslations.Common_Confirmation)],
                    string.Format(LocalizationManager[nameof(kCollectTranslations.Views_Settings_DialogConfirmPruneDb_Message)]),
                    LocalizationManager[nameof(kCollectTranslations.Common_Ok)],
                    LocalizationManager[nameof(kCollectTranslations.Common_Cancel)]);
            if (!confirm) return;
            using var bi = BusyIndicator;
            bi.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Settings_BusyText_PruneDb)];
            await Task.Run(this.dataService.PruneAllAsync);
            Preferences.Remove(PreferenceKeys.SYNC_TIME);
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Menu_Toast_SuccessfulDataPrune)]);
        }, () => !IsBusy);
        IsBusyChanged += (_, _) => PruneDB.ChangeCanExecute();

        BackPressCommand = new Command(async () => await ShowFlyoutMenuOnBackPress(), () => !IsBusy);
    }

    internal void RefreshData()
    {
        OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs(null));
    }
}