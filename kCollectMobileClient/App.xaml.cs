using kCollectMobileClient.Services;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels;

namespace kCollectMobileClient;

public partial class App : Application
{
    public App(AppShellViewModel appShellViewModel, IDataService dataService)
    {
        InitializeComponent();
        MainPage = new AppShell(appShellViewModel);
    }
}