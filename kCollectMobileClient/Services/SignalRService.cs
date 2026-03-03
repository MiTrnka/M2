using AutoMapper;
using CommunityToolkit.Mvvm.Messaging;
using KCollect.Shared.DTO.Mobile.Entities;
using KCollect.Shared.SignalR;
using kCollectMobileClient.Messaging;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services.Interface;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;

namespace kCollectMobileClient.Services;

public class SignalRService
{
    private bool enabled = false;
    private readonly DataService dataService;
    private readonly ILocalizationManager localizationManager;
    private readonly IMapper mapper;

    public event EventHandler? Connected;
    public HubConnection Connection { get; private set; }
    public SignalRService(IUserLoginData userLoginData, IConfiguration configuration, DataService dataService, ILocalizationManager localizationManager, IMapper mapper)
    {
        var hubUri = new Uri($"{configuration?["AppSettings:kCollectAPIBaseUrl"] ?? throw new Exception("Can't find 'AppSettings:kCollectAPIBaseUrl' section in config!")}{HubUrls.V1}");
        Connection = new HubConnectionBuilder()
            .WithUrl(hubUri, opt =>
            {
                opt.AccessTokenProvider = () => Task.FromResult(userLoginData.JwtSecurityToken?.RawData);
            })
            .Build();
        this.dataService = dataService;
        this.localizationManager = localizationManager;
        this.mapper = mapper;
        Connection.Closed += async (_) =>
        {
            if (enabled) await StartAsync();
        };
        RegisterHubMethods();
        RegisterMessangerMethods();
    }

    public async Task StartAsync()
    {
        enabled = true;
        while (enabled)
        {
            try
            {
                if (Connection.State == HubConnectionState.Connected) break;
                await Connection.StartAsync();
                Connected?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                await Task.Delay(TimeSpan.FromSeconds(15));
            }
        }

    }

    public async Task StopAsync()
    {
        if (!enabled) return;
        enabled = false;
        await Connection.StopAsync();
    }

    private void RegisterMessangerMethods()
    {
        WeakReferenceMessenger.Default.Register<DataUpdatedInClientMessage>(this, async (sender, msg) =>
        {
            if (Connection.State == HubConnectionState.Connected)
            {
                await Connection.SendAsync(HubMethods.DATA_UPDATE_FROM_CLIENT, mapper.Map<List<Data>>(msg.Value));
                await dataService.MarkDataSynced(msg.Value.Select(data => data.Id));
            }
        });

        WeakReferenceMessenger.Default.Register<DataDeletedInClientMessage>(this, async (sender, msg) =>
        {
            if (Connection.State == HubConnectionState.Connected)
            {
                await Connection.SendAsync(HubMethods.DATA_DELETE_FROM_CLIENT, mapper.Map<List<Guid>>(msg.Value));
            }
        });
    }

    private void RegisterHubMethods()
    {
        Connection.On<ProcessDefinition>(HubMethods.PROCESS_DEFINITION_UPDATE_TO_CLIENT, ProcessDefinitionUpdate);
        Connection.On<ProcessStateMachinesIds>(HubMethods.PROCESS_DEFINITION_DELETE_TO_CLIENT, ProcessDefinitionDelete);
        Connection.On<ProcessStateMachinesIds>(HubMethods.PROCESS_RENAME_TO_CLIENT, ProcessRename);
        Connection.On<string>(HubMethods.GLOBAL_DATA_DEFINITION_UPDATE_TO_CLIENT, GlobalDataDefinitionUpdate);
        Connection.On<List<Data>>(HubMethods.DATA_UPDATE_TO_CLIENT, DataUpdate);
        Connection.On<List<Guid>>(HubMethods.DATA_DELETE_TO_CLIENT, DataDelete);
        Connection.On<List<Data>>(HubMethods.GLOBAL_DATA_UPDATE_TO_CLIENT, GlobalDataUpdate);
        Connection.On<List<Guid>>(HubMethods.GLOBAL_DATA_DELETE_TO_CLIENT, GlobalDataDelete);
    }

    private async Task ProcessDefinitionUpdate(ProcessDefinition pd)
    {
        var stateMachine = Serializator.Deserialize<Kodys.Diagram.Data.StateMachine>(pd.Definition);
        if (stateMachine is not null)
        {
            var data = new Objects.Process
            {
                Id = stateMachine.Id.Id,
                Name = pd.Name,
                StateMachine = stateMachine
            };
            await dataService.AddOrUpdateProcess(data);
            WeakReferenceMessenger.Default.Send(new ProcessUpdateMessage(data));
            WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(string.Format(localizationManager[nameof(kCollectTranslations.SignalR_ProcessUpdated_Message)], pd.Name)));
        }
    }

    private async Task ProcessDefinitionDelete(ProcessStateMachinesIds pd)
    {
        foreach (var id in pd.Ids)
        {
            await dataService.DeleteProcess(id);
            WeakReferenceMessenger.Default.Send(new ProcessDeleteMessage(id));
        }
    }

    private async Task ProcessRename(ProcessStateMachinesIds pd)
    {
        if (pd.Ids.Count == 0) return;
        foreach (var id in pd.Ids)
        {
            await dataService.RenameProcess(id, pd.Name);
            WeakReferenceMessenger.Default.Send(new ProcessMetadataUpdateMessage(new Objects.ProcessMetadata { Id = id, Name = pd.Name}));
        }
        WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(string.Format(localizationManager[nameof(kCollectTranslations.SignalR_ProcessUpdated_Message)], pd.Name)));
    }

    private async Task GlobalDataDefinitionUpdate(string def)
    {
        var globalDataDefinition = Serializator.Deserialize<Kodys.Diagram.Data.StateMachine>(def);
        if (globalDataDefinition is not null)
        {
            await dataService.AddOrUpdateGlobalDefinition(globalDataDefinition);
            WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(localizationManager[nameof(kCollectTranslations.SignalR_GlobalDataDefinitionUpdated_Message)]));
        }
    }

    private async Task DataUpdate(List<Data> data)
    {
        var appData = mapper.Map<List<Objects.Data>>(data);
        if (appData is not null && appData.Count > 0)
        {
            await dataService.AddOrUpdateRangeData(appData);
            WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(localizationManager[nameof(kCollectTranslations.SignalR_DataUpdated_Message)]));
        }
    }

    private async Task DataDelete(List<Guid> ids)
    {
        await dataService.RemoveData(ids);
        WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(localizationManager[nameof(kCollectTranslations.SignalR_DataUpdated_Message)]));
    }

    private async Task GlobalDataUpdate(List<Data> data)
    {
        var appData = mapper.Map<List<Objects.GlobalData>>(data);
        if (appData is not null && appData.Count > 0)
        {
            await dataService.AddOrUpdateRangeGlobalData(appData);
            WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(localizationManager[nameof(kCollectTranslations.SignalR_GlobalDataUpdated_Message)]));
        }
    }

    private async Task GlobalDataDelete(List<Guid> ids)
    {
        await dataService.RemoveGlobalData(ids);
        WeakReferenceMessenger.Default.Send(new SignalRUpdateMessage(localizationManager[nameof(kCollectTranslations.SignalR_GlobalDataUpdated_Message)]));
    }
}
