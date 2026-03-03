using kCollectMobileClient.Services.Interface;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;

namespace kCollectMobileClient.ViewModels.Base;

public abstract class ModalViewModelBase<T> : ScannerViewModelBase where T: class
{
    private readonly TaskCompletionSource<T?> completionSource = new();

    public Task<T?> ModalResult => completionSource.Task;
    public T? Result { get; set; }

    public ModalViewModelBase(ILocalizationManager localizationManager,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger logger,
        IScannerService scannerService) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService)
    {

    }

    public async Task Close()
    {
        await Shell.Current.Navigation.PopModalAsync();
    }

    protected override void NavigatedFrom()
    {
        completionSource.SetResult(Result);
        base.NavigatedFrom();
    }
}
