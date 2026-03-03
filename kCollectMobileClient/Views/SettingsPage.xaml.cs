using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    public SettingsPage(SettingsViewModel viewModel) : this()
    {
        this.SetViewModel(viewModel);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SettingsViewModel viewModel)
        {
            viewModel.RefreshData();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SettingsViewModel viewModel && viewModel.BackPressCommand.CanExecute(null))
        {
            viewModel.BackPressCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}