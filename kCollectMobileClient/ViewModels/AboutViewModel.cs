using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;

namespace kCollectMobileClient.ViewModels;

public class AboutViewModel : ViewModelBase
{
    public Command BackPressCommand { get; set; }

    public AboutViewModel(
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger<AboutViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService) {
        BackPressCommand = new Command(async () => await ShowFlyoutMenuOnBackPress(), () => !IsBusy);
    }

    public string Version => VersionTracking.CurrentVersion;
}
