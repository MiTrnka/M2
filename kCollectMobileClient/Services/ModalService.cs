using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using kCollectMobileClient.Views.Modal;

namespace kCollectMobileClient.Services;

public class ModalService(IServiceProvider Provider, IParameterStorage ParameterStorage)
{
    public async Task<TResult?> ModalPageResultAsync<TPage, TResult>(Action<IParameterStorage>? setParameters = null) where TPage : ModalPageBase<TResult> where TResult : class
    {
        setParameters?.Invoke(ParameterStorage);
        var modalPage = Provider.GetService<TPage>() ?? throw new Exception($"You forget to register {typeof(TPage)} in DI container!");
        if (modalPage.BindingContext is not ModalViewModelBase<TResult> viewModel) throw new ArgumentException("ViewModel must be ModalViewModelBase<T>");
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Shell.Current.Navigation.PushModalAsync(modalPage);
        });
        return await viewModel.ModalResult;
    }
}
