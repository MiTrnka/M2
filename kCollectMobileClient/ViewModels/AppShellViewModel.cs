using AutoMapper;
using kCollectMobileClient.Service;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.Services;

namespace kCollectMobileClient.ViewModels;

public class AppShellViewModel : ViewModelBase {
    private readonly SignalRService signalRService;

    public Command ImportCommand { get; set; }
    public Command ExportCommand { get; set; }
    public Command BackPressCommand { get; set; }
    public Command HelpCommand { get; set; }
    public Command LogoutCommand { get; set; }
    public Command TestCommand { get; set; }
    public IActualProcessNameProvider ActualProcessNameProvider { get; }
    public bool IsSignalRConnected { get; set; }

    public AppShellViewModel(
        IkCollectAPI kCollectAPI,
        IDataService dataService,
        IMapper mapper,
        IActualProcessNameProvider actualProcessNameProvider,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        SignalRService signalRService,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        IUserLoginData userLoginData,
        ILogger<AppShellViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService) {
        ImportCommand = GetCatchDelegateCommand(async () => await ImportAll(kCollectAPI, dataService, mapper), () => !IsBusy);

        ExportCommand = GetCatchDelegateCommand(async () => await ExportAll(kCollectAPI, dataService, mapper), () => !IsBusy);

        BackPressCommand = new Command(async () => await ShowFlyoutMenuOnBackPress(), () => !IsBusy);

        HelpCommand = GetCatchDelegateCommand(async () => {
            Uri uri = new($"https://www.kodys.cz?class={Shell.Current.CurrentPage.GetType()}");  // After docs are made change url
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
        }, () => !IsBusy);

        LogoutCommand = GetCatchDelegateCommand(async () =>
        {
            await signalRService.StopAsync();
            await LogoutAndNavigateToLoginPage();
        }, () => !IsBusy);
        ActualProcessNameProvider = actualProcessNameProvider;
        this.signalRService = signalRService;
        this.signalRService.Connection.Closed += (sender) =>
        {
            IsSignalRConnected = false;
            RaisePropertyChanged(nameof(IsSignalRConnected));
            return Task.CompletedTask;
        };
        this.signalRService.Connected += (sender, _) =>
        {
            IsSignalRConnected = true;
            RaisePropertyChanged(nameof(IsSignalRConnected));
        };
    }
}
