using kCollectMobileClient.ViewModels;
using kCollectMobileClient.ViewModels.Base;

namespace kCollectMobileClient;

public partial class AppShell : Shell
{
    public AppShell(AppShellViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        if (Shell.Current.CurrentPage.BindingContext is ScannerViewModelBase vm)
        {
            if (!vm.Initialized) vm.InitializeAsync(new Dictionary<string, object>());
        }
    }
}