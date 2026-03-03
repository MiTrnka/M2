using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class FeedbackPage : ContentPage
{
    public FeedbackPage()
    {
        InitializeComponent();
    }
    public FeedbackPage(FeedbackViewModel viewModel): this()
    {
        this.SetViewModel(viewModel);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is FeedbackViewModel viewModel && viewModel.BackPressCommand.CanExecute(null))
        {
            viewModel.BackPressCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}