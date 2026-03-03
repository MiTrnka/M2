using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.Resources.Translations;
using KCollect.Shared.DTO.Mobile.Requests;
using AutoMapper;
using kCollectMobileClient.Service;
using kCollectMobileClient.Objects;
using CommunityToolkit.Maui.Alerts;
using ApiEntities = KCollect.Shared.DTO.Mobile.Entities;
using kCollectMobileClient.Services;
using Kodys.Diagram.Data;
using KCollect.Shared.DTO.Mobile.Responses;
using kCollectMobileClient.Common;
namespace kCollectMobileClient.ViewModels.Base;

[ScannerInitialState(ScannerState.Disable)]
public abstract class ViewModelBase : ScannerViewModelBase
{
    protected event EventHandler? DataChanged;

    protected ViewModelBase(
        ILocalizationManager localizationManager,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger logger,
        IScannerService scannerService) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService)
    {
    }

    protected override void OnScan(Barcode barcode) { }
    internal void RaiseDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);

    protected async Task ImportAll(IkCollectAPI kCollectAPI, IDataService dataService, IMapper mapper)
    {
        try
        {
            Shell.Current.FlyoutIsPresented = false;
            var currentPageContext = this;
            if (Shell.Current.CurrentPage.BindingContext is ViewModelBase viewModelBase)
            {
                currentPageContext = viewModelBase;
            }
            using (var busyIndicator = currentPageContext.BusyIndicator)
            {
                await Task.Run(async () =>
                {
                    busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_DownloadingStateMachines)];
                    var processesJsonApi = await kCollectAPI.DownloadJsonProcessesAsync();

                    busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_SavingStateMachines)];

                    await ParseAndSaveProcessesV2(dataService, processesJsonApi);
                    busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_DownloadingImportData)];
                    DateTime? syncDatetime = Preferences.ContainsKey(PreferenceKeys.SYNC_TIME) ? Preferences.Get(PreferenceKeys.SYNC_TIME, DateTime.MinValue) : null;
                    var data = await kCollectAPI.DownloadJsonDataAsync(syncDatetime);

                    busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_SavingImportData)];
                    var appData = mapper.Map<List<Objects.Data>>(data.Data);
                    await dataService.AddOrUpdateRangeData(appData);
                    var appGlobalData = mapper.Map<List<Objects.GlobalData>>(data.GlobalData);
                    await dataService.AddOrUpdateRangeGlobalData(appGlobalData);
                    Preferences.Set(PreferenceKeys.SYNC_TIME, data.SyncTime);
                });
            }
            currentPageContext.RaiseDataChanged();
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Menu_Toast_SuccessfulImportData)]);
        }
        catch (OperationCanceledException)
        {
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Common_Error_NoConnection)]);
        }
        catch (Exception ex)
        {
            await ProcessExceptionAsync(ex);
        }
    }

    protected async Task ExportAll(IkCollectAPI kCollectAPI, IDataService dataService, IMapper mapper)
    {
        try
        {
            Shell.Current.FlyoutIsPresented = false;
            var currentPageContext = this;
            if (Shell.Current.CurrentPage.BindingContext is ViewModelBase viewModelBase)
            {
                currentPageContext = viewModelBase;
            }
            using (var busyIndicator = currentPageContext.BusyIndicator)
            {
                busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_CollectingExportData)];
                var data = await dataService.GetDataForSync();
                if (data.Count == 0)
                {
                    await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Menu_Toast_NotingToExport)]);
                    return;
                }
                var syncTime = data.Max(d => d.SavedUTC!.Value); // GetDataForSync return only data with SavedUTC set
                var dataApi = mapper.Map<List<ApiEntities.Data>>(data);
                busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Menu_BusyText_SendingExportData)];
                await kCollectAPI.UploadJsonDataAsync(new UploadJsonDataRequest { Data = dataApi });
                await dataService.MarkDataSynced(syncTime);
            }
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Menu_Toast_SuccessfulExportData)]);
        }
        catch (OperationCanceledException)
        {
            await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Common_Error_NoConnection)]);
        }
        catch (ApiException apiException)
        {
            await ProcessExceptionAsync(apiException);
        }
    }

    protected async Task ParseAndSaveProcessesV2(IDataService dataService, DownloadJsonStateMachinesResponse processesJsonApi)
    {
        var processesJson = processesJsonApi.Processes?
                    .Select(p => new { Process = Serializator.Deserialize<StateMachine>(p.Definition), p.Name, p.Definition })
                    .Where(p => p.Process is not null && p.Name is not null)
                    .Select(p => new Process { Id = p.Process!.Id.Id, Name = p.Name!, StateMachine = p.Process })
                    .ToList() ?? [];
        var globalDataDefinition = processesJsonApi.GlobalDataDefinition is not null
            ? Serializator.Deserialize<StateMachine>(processesJsonApi.GlobalDataDefinition)
            : EmptyStateMachine();
        await dataService.AddOrUpdateProcess(processesJson);
        await dataService.AddOrUpdateGlobalDataDefinition([globalDataDefinition]);
    }

    private StateMachine EmptyStateMachine() => new() { Id = new StateMachineId(Guid.CreateVersion7()) };
}
