using AutoMapper;
using CommunityToolkit.Mvvm.Messaging;
using kCollectMobileClient.Common;
using kCollectMobileClient.Messaging;
using kCollectMobileClient.Objects;
using kCollectMobileClient.Objects.VisualContainers;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Service;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;


namespace kCollectMobileClient.ViewModels;

public class ProcessesListViewModel : ViewModelBase
{
    private readonly IkCollectAPI kCollectAPI;
    private readonly IDataService dataService;
    private readonly IMapper mapper;
    private bool isCollectionEmpty;
    private bool syncCompleted;

    public ObservableRangeCollection<ProcessMetadata> Processes { get; private set; }
    public Command ProcessSelected { get; private set; }
    public Command RefreshCommand { get; private set; }
    public Command BackPressCommand { get; set; }

    public bool IsCollectionEmpty { get => isCollectionEmpty; private set { base.SetProperty(ref isCollectionEmpty, value); } }

    private bool isRefreshing;
    public bool IsRefreshing
    {
        get => isRefreshing;
        set { base.SetProperty(ref isRefreshing, value); }
    }

    public ProcessesListViewModel(
        IkCollectAPI kCollectAPI,
        IDataService dataService,
        IMapper mapper,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger<ProcessesListViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService) 
    {
        Processes = new();
        this.kCollectAPI = kCollectAPI;
        this.dataService = dataService;
        this.mapper = mapper;
        IsRefreshing = false;
        ProcessSelected = GetCatchDelegateCommand<ProcessMetadata>(async smd =>
        {
            using var busyIndicator = BusyIndicator;
            ParameterStorage.AddOrReplace(ParameterStorageKeys.ProcessMetadata, smd);
            await Shell.Current.GoToAsync($"{NavigationKeys.Process}");
        }, (_) => !IsBusy);
        RefreshCommand = GetCatchDelegateCommand(async () =>
        {
            try
            {
                if (IsBusy) return;
                IsRefreshing = true;
                await base.ImportAll(kCollectAPI, dataService, mapper);
            }
            finally
            {
                IsRefreshing = false;
            }
        }, () => !IsBusy && !IsRefreshing);
        BackPressCommand = new Command(async () => await ShowFlyoutMenuOnBackPress(), () => !IsBusy);
        DataChanged += async (sender, _) =>
        {
            using var busyIndicator = BusyIndicator;
            IsCollectionEmpty = false;
            await LoadProcessesAsync();
        };
        syncCompleted = false;
        WeakReferenceMessenger.Default.Register<ProcessMetadataUpdateMessage>(this, (sender, msg) => RaiseDataChanged());
        WeakReferenceMessenger.Default.Register<ProcessDeleteMessage>(this, (sender, msg) => RaiseDataChanged());
    }

    public override async Task InitializeAsync(IDictionary<string, object> parameters)
    {
        using var busyIndicator = BusyIndicator;
        busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Process_BusyText_LoadingProcesses)];
        await LoadProcessesAsync();
    }

    public async Task LoadProcessesAsync()
    {
        IsCollectionEmpty = false;
        var processes = await Task.Run(dataService.GetProcessesMetadataAsync);
        if (processes.Count == 0 && !syncCompleted)
        {
            await base.ImportAll(kCollectAPI, dataService, mapper);
            processes = await Task.Run(dataService.GetProcessesMetadataAsync);
            syncCompleted = true;
        }
        Processes.ReplaceRange(processes.OrderBy(sm => sm?.Name));
        IsCollectionEmpty = processes.Count == 0;
        RaisePropertyChanged(nameof(IsCollectionEmpty));
    }
}
