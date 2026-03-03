using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
    }
    public AboutPage(AboutViewModel viewModel): this()
    {
        this.SetViewModel(viewModel);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is AboutViewModel viewModel && viewModel.BackPressCommand.CanExecute(null))
        {
            viewModel.BackPressCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}