using Microsoft.Extensions.Logging;
using Kodys.Maui.BarcodeScanning;
using CommunityToolkit.Maui;
using kCollectMobileClient.Services;
using kCollectMobileClient.Service;
using AutoMapper;
using kCollectMobileClient.AutoMapper;
using Microsoft.Extensions.Configuration;
using kCollectMobileClient.Services.Configuration;
using System.Net.Http.Headers;
using kCollectMobileClient.ViewModels.Base;
using kCollectMobileClient.Views;
using kCollectMobileClient.Common;
using kCollectMobileClient.ViewModels;
using kCollectMobileClient.Services.Interface;
using Kodys.StateMachineEngine;
using Microsoft.Extensions.DependencyInjection;
using kCollectMobileClient.Views.Modal;
using kCollectMobileClient.ViewModels.ModalViewModel;

namespace kCollectMobileClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .RegisterAppShellSingleton()
            .RegisterPages()
            .RegisterModalPages()
            .RegisterNonFlyoutRoutes()
            .RegisterServices()
            .AddScanner();

#if DEBUG
		builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    public static MauiAppBuilder RegisterAppShellSingleton(this MauiAppBuilder mauiAppBuilder)
    {
        mauiAppBuilder.Services.AddSingleton<AppShellViewModel>();
        return mauiAppBuilder;
    }

    public static MauiAppBuilder RegisterNonFlyoutRoutes(this MauiAppBuilder mauiAppBuilder)
    {
        Routing.RegisterRoute($"{NavigationKeys.ProcessesList}/{NavigationKeys.Process}", typeof(ProcessPage));
        return mauiAppBuilder;
    }

    public static MauiAppBuilder RegisterServices(this MauiAppBuilder mauiAppBuilder)
    {
        var services = mauiAppBuilder.Services;
        services.AddSingleton<IPlatformAgnosticConfigurationProvider>(_ => new AppsettingsPlatformAgnosticConfigurationProvider());
        services.AddConfiguration();
        services.AddLogging(logging =>
        {
            logging.AddDebug();
        });
        services.AddSingleton((_) =>
        {
            var config = new MapperConfiguration(c => c.AddProfile<DataProfile>());
            return config.CreateMapper();
        });

        services.AddSingleton((_) => new kCollectClientDbContextFactory());
        services.AddSingleton<DataService>();
        services.AddSingleton<IDataService>(serviceProvider => serviceProvider.GetService<DataService>()!);
        services.AddSingleton<IPersistantDataStorage>(serviceProvider => serviceProvider.GetService<DataService>()!);

        services.AddSingleton(serviceProvider =>
        {
            var client = new HttpClient()
            {
                Timeout = new TimeSpan(0, 0, 600),
                MaxResponseContentBufferSize = int.MaxValue,
            };
            var userLoginData = serviceProvider.GetService<IUserLoginData>();
            if (userLoginData?.JwtSecurityToken?.ValidTo > DateTime.Now)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userLoginData.JwtSecurityToken.RawData);
            }
            return client;
        });
        services.AddSingleton<IkCollectAPI>(serviceProvider =>
        {
            var config = serviceProvider.GetService<IConfiguration>();
            var httpClient = serviceProvider.GetService<HttpClient>() ?? throw new Exception("Can't get HttpClient from serviceProvider!");
            var kCollectApi = new kCollectAPI(
                config?["AppSettings:kCollectAPIBaseUrl"] ?? throw new Exception("Can't find 'AppSettings:kCollectAPIBaseUrl' section in config!"),
                httpClient);
            return kCollectApi;
        });
        services.AddSingleton<IUserLoginData>(_ => new UserLoginData());
        services.AddSingleton<IUserSettings>(sp => new UserSettings(sp?.GetService<IUserLoginData>()));
        services.AddSingleton<ILocalizationManager>(serviceProvider => new LocalizationManager(serviceProvider?.GetService<IUserSettings>()?.Culture));
        services.AddSingleton<IActualProcessNameProvider, ActualProcessNameProvider>();
        services.AddSingleton<IParameterStorage, ParameterStorage>();
        services.AddSingleton<ModalService>();
        services.AddSingleton<SignalRService>();
        services.AddScoped<ISoundPlayer, SoundPlayer>();
        services.AddScoped<IKeyboardHelper, KeyboardHelper>();
        return mauiAppBuilder;
    }

    internal static MauiAppBuilder RegisterPages(this MauiAppBuilder mauiAppBuilder)
    {
        return mauiAppBuilder
            .RegisterPage<AboutPage, AboutViewModel>()
            .RegisterPage<LoginPage, LoginViewModel>()
            .RegisterPage<ProcessesListPage, ProcessesListViewModel>()
            .RegisterPage<ProcessPage, ProcessViewModel>()
            .RegisterPage<FeedbackPage, FeedbackViewModel>()
            .RegisterPage<SettingsPage, SettingsViewModel>()
            ;
    }

    internal static MauiAppBuilder RegisterModalPages(this MauiAppBuilder mauiAppBuilder)
    {
        return mauiAppBuilder
            .RegisterPage<SelectDataModalPage, SelectDataModalViewModel>()
            ;
    }

    internal static MauiAppBuilder RegisterPage<TPage, TViewModel>(this MauiAppBuilder mauiAppBuilder)
        where TPage : Page
        where TViewModel: ScannerViewModelBase
    {
        mauiAppBuilder.Services
            .AddTransient<TPage>()
            .AddTransient<TViewModel>();
        return mauiAppBuilder;
    }

    internal static MauiAppBuilder RegisterModalPage<TPage, TModal, TViewModel>(this MauiAppBuilder mauiAppBuilder)
        where TPage : ModalPageBase<TModal>
        where TViewModel : ModalViewModelBase<TModal>
        where TModal : class
    {
        mauiAppBuilder.Services
            .AddTransient<TPage>()
            .AddTransient<TViewModel>();
        return mauiAppBuilder;
    }
}