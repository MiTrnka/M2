using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;
using kCollectMobileClient.Common;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.ViewModels.Base;

public abstract class ScannerViewModelBase : ScannerViewModel, IQueryAttributable
{
    public delegate void IsBusyEventHandler(object sender, BooleanEventArgs e);
    public event IsBusyEventHandler? IsBusyChanged;
    private string busyText = string.Empty;
    private bool isBusy;

    protected ScannerViewModelBase(
        ILocalizationManager localizationManager,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger logger,
        IScannerService scannerService) : base(scannerService, logger)
    {
        LocalizationManager = localizationManager;
        UserLoginData = userLoginData;
        UserSettings = userSettings;
        ParameterStorage = parameterStorage;
        ScannerService = scannerService;
    }

    public string BusyText { get => busyText; private set => SetProperty(ref busyText, value); }
    public bool IsBusy
    {
        get => isBusy;
        private set
        {
            SetProperty(ref isBusy, value);
            IsBusyChanged?.Invoke(this, new BooleanEventArgs(value));
        }
    }

    public ILocalizationManager LocalizationManager { get; }
    public IUserLoginData UserLoginData { get; }
    public IParameterStorage ParameterStorage { get; }
    public IUserSettings UserSettings { get; }
    public new IScannerService ScannerService { get; }
    protected internal bool Initialized { get; set; } = false;

    public virtual Task InitializeAsync(IDictionary<string, object> parameters)
    {
        Initialized = true;
        return Task.CompletedTask;
    }

    protected Task ShowFlyoutMenuOnBackPress()
    {
        Shell.Current.FlyoutIsPresented = true;
        return Task.CompletedTask;
    }

    protected async Task LogoutAndNavigateToLoginPage()
    {
        // TODO: Remove JWT token from http client?
        UserLoginData.ClearData();
        LocalizationManager.CurrentCulture = UserSettings.Culture;
        await Shell.Current.GoToAsync($"//{NavigationKeys.Login}");
    }

    protected async Task ProcessExceptionAsync(Exception ex, bool showDialog = true)
    {
        Logger?.LogError(ex, ex.Message);
        if (showDialog)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.DisplayAlert(
                        LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Title)],
                        $"{LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Message)]}: {ex.GetBaseException().Message}",
                        LocalizationManager[nameof(kCollectTranslations.Common_Ok)]);
            });
        }
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        try {
            if (!Initialized)
            {
                Initialized = true;
                await InitializeAsync(query);
            }
        }
        catch (Exception ex) {
            await ProcessExceptionAsync(ex, true);
        }
    }

    public Command GetCatchDelegateCommand(Action executeMethod, Func<bool> canExecuteMethod)
    {
        var guardedMethod = new Action(async () =>
        {
            try
            {
                if (executeMethod is null) return;
                executeMethod();
            }
            catch (Exception ex)
            {
                await ProcessExceptionAsync(ex, true);
            }
        });
        return new Command(guardedMethod, canExecuteMethod);
    }

    public Command GetCatchDelegateCommand(Func<Task> executeMethod, Func<bool> canExecuteMethod)
    {
        var guardedMethod = new Action(async () =>
        {
            try
            {
                if (executeMethod is null) return;
                await executeMethod();
            }
            catch (Exception ex)
            {
                await ProcessExceptionAsync(ex, true);
            }
        });
        return new Command(guardedMethod, canExecuteMethod);
    }

    public Command<T> GetCatchDelegateCommand<T>(Action<T> executeMethod, Func<T, bool> canExecuteMethod)
    {
        var guardedMethod = new Action<T>(async (data) =>
        {
            try
            {
                if (executeMethod is null) return;
                executeMethod(data);
            }
            catch (Exception ex)
            {
                await ProcessExceptionAsync(ex, true);
            }
        });
        return new Command<T>(guardedMethod, canExecuteMethod);
    }

    public Command<T> GetCatchDelegateCommand<T>(Func<T,Task> executeMethod, Func<T, bool> canExecuteMethod)
    {
        var guardedMethod = new Action<T>(async (data) =>
        {
            try
            {
                if (executeMethod is null) return;
                await executeMethod(data);
            }
            catch (Exception ex)
            {
                await ProcessExceptionAsync(ex, true);
            }
        });
        return new Command<T>(guardedMethod, canExecuteMethod);
    }

    public BusyIndicatorGuard BusyIndicator => new(this);

    public sealed class BusyIndicatorGuard : IDisposable
    {
        private readonly ScannerViewModelBase viewModel;
        public BusyIndicatorGuard(ScannerViewModelBase viewModel)
        {
            this.viewModel = viewModel;
            MauiHelper.EnsureUIThread(() => this.viewModel.IsBusy = true);
            //this.viewModel.IsBusy = true;
        }

        public string BusyText
        {
            get => viewModel.BusyText;
            set
            {
                MauiHelper.EnsureUIThread(() => viewModel.BusyText = value);
                //viewModel.BusyText = value;
            }
        }

        public void Dispose()
        {
            MauiHelper.EnsureUIThread(() => this.viewModel.IsBusy = false);
            //this.viewModel.IsBusy = false;
        }
    }
}
