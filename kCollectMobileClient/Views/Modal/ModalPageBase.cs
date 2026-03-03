using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views.Modal;

public class ModalPageBase<T> : ContentPage where T: class
{
    public ModalPageBase(ModalViewModelBase<T> viewModel)
    {
        this.SetViewModel(viewModel);
    }
}
