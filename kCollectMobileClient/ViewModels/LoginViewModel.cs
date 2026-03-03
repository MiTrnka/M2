using kCollectMobileClient.Services;
using System.Net.Http.Headers;
using kCollectMobileClient.Common;
using kCollectMobileClient.ViewModels.Base;
using kCollectMobileClient.Service;
using KCollect.Shared.DTO.Common.Requests;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Logging;
using Kodys.Maui.BarcodeScanning;
using CommunityToolkit.Maui.Alerts;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly HttpClient httpClient;
    private readonly kCollectClientDbContextFactory kCollectClientDbContextFactory;
    private readonly IKeyboardHelper keyboardHelper;
    private readonly SignalRService signalRService;
    private readonly IkCollectAPI kCollectAPI;
    private IUserSettings userSettings = null!;  // it is set through property setter 
    private string? password;
    private string? username;
    private bool isPasswordHidden;
    public LoginViewModel(
        IkCollectAPI kCollectAPI,
        HttpClient httpClient,
        kCollectClientDbContextFactory kCollectClientDbContextFactory,
        IUserSettings userSettings,
        IKeyboardHelper keyboardHelper,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        SignalRService signalRService,
        IUserLoginData userLoginData,
        IParameterStorage parameterStorage,
        ILogger<LoginViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService) 
    {
        this.kCollectAPI = kCollectAPI;
        this.httpClient = httpClient;
        this.kCollectClientDbContextFactory = kCollectClientDbContextFactory;
        this.keyboardHelper = keyboardHelper;
        this.signalRService = signalRService;
        UserSettings = userSettings;
        LoginCommand = GetCatchDelegateCommand(LoginAsync, () => !IsBusy && Username?.Length > 0 && Password?.Length > 0);
        ToggleShowPasswordCommand = new Command(() => IsPasswordHidden = !IsPasswordHidden);
        IsBusyChanged += (sender, e) => LoginCommand?.ChangeCanExecute();
        IsPasswordHidden = true;
        _ = Init();
    }

    public Command LoginCommand { get; }
    public Command ToggleShowPasswordCommand { get; }
    public string Version => VersionTracking.CurrentVersion;
    public string? Password
    {
        get => password;
        set
        {
            SetProperty(ref password, value);
            LoginCommand.ChangeCanExecute();
        }
    }
    public string? Username
    {
        get => username;
        set
        {
            SetProperty(ref username, value);
            LoginCommand.ChangeCanExecute();
        }
    }

    public bool IsPasswordHidden {
        get => isPasswordHidden;
        set {
            SetProperty(ref isPasswordHidden, value);
            RaisePropertyChanged(nameof(IsPasswordVisible));
        }
    }
    public bool IsPasswordVisible => !IsPasswordHidden;

    public IUserSettings UserSettings {
        get => userSettings;
        set {
            userSettings = value;
            RaisePropertyChanged();
        }
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password)) return;
        keyboardHelper.HideKeyboard();

        try
        {
            using var busyIndicator = BusyIndicator;
            await Task.Run(async () =>
            {
                busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Login_BusyText_Logging)];
                var login = await kCollectAPI.LoginUserAsync(new LoginUserRequest { UserName = Username, Password = Password });
                UserLoginData.JwtSecurityToken = new JwtSecurityTokenHandler().ReadJwtToken(login.BearerToken);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.BearerToken);
                busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Login_BusyText_GeneratingDB)];
                if (string.IsNullOrEmpty(UserLoginData.UserName))
                    throw new Exception("Login data does NOT contains UserName claim");
                if (!UserSettings.IsCultureSaved)
                {
                    UserSettings.Culture = LocalizationManager.CurrentCulture;
                }
                LocalizationManager.CurrentCulture = UserSettings.Culture;
                await kCollectClientDbContextFactory.InitAsync($"Data Source={Path.Combine(FileSystem.AppDataDirectory, $"kCollect_{UserLoginData.UserName}.db3")}");
                ClearLoginCredentials();
                // BusyIndicator is disposed here and so it can set IsBusy automatically
                await Shell.Current.GoToAsync($"//{NavigationKeys.ProcessesList}");
                if (UserSettings.SignalRHubConnection) await signalRService.StartAsync();
            });
        }
        catch (ApiException ex)
        {
            if (ex.StatusCode == 401)
            {
                await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Login_Error_Unauthorized)]);
            }
        }
        catch (OperationCanceledException)
        {
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Common_Error_NoConnection)]);
        }
    }

    public async Task Init()
    {
        using var busyIndicator = BusyIndicator;
        if (userSettings.AutomaticLoginIfPossible && UserLoginData.JwtSecurityToken?.ValidTo > DateTime.Now && !string.IsNullOrEmpty(UserLoginData.UserName))
        {
            await kCollectClientDbContextFactory.InitAsync($"Data Source={Path.Combine(FileSystem.AppDataDirectory, $"kCollect_{UserLoginData.UserName}.db3")}");
            LocalizationManager.CurrentCulture = UserSettings.Culture;
            await Shell.Current.GoToAsync($"//{NavigationKeys.ProcessesList}");
            if (UserSettings.SignalRHubConnection) await signalRService.StartAsync();
        }
        else
        {
            UserLoginData.ClearData();
            LocalizationManager.CurrentCulture = UserSettings.Culture;
        }
    }

    private void ClearLoginCredentials()
    {
        Username = string.Empty;
        Password = string.Empty;
    }
}
