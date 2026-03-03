using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class ProcessesListPage : ContentPage
{
    public ProcessesListPage()
    {
        InitializeComponent();
    }

    public ProcessesListPage(ProcessesListViewModel viewModel) : this()
    {
        this.SetViewModel(viewModel);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is ProcessesListViewModel viewModel && viewModel.BackPressCommand.CanExecute(null))
        {
            viewModel.BackPressCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}