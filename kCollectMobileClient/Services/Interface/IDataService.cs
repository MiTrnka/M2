using System.Text.Json.Nodes;
using Kodys.Diagram.Data.Nodes;
using Kodys.Diagram.Data.Parts;
using kCollectMobileClient.Objects;
using Kodys.Diagram.Data;
using Kodys.Diagram.Data.Arguments;

namespace kCollectMobileClient.Services.Interface;

public interface IDataService
{
    Task PruneAllAsync();

    Task AddOrUpdateData(JsonObject jsonObject);
    //Task AddOrUpdateGlobalData(JsonObject jsonObject);
    Task<List<JsonObject>> FindData(NodeId dataNodeId);
    Task<List<JsonObject>> FindData(NodeId dataNodeId, NodeId ancestorId, PartId ancestorDataPartId);
    Task<List<JsonObject>> FindGlobalData(NodeId dataNodeId);
    Task<List<JsonObject>> FindGlobalData(NodeId dataNodeId, NodeId ancestorId, PartId ancestorDataPartId);
    Task<List<JsonObject>> FindDataByPartValue(NodeId dataNodeId, PartId findByDataPartId, JsonNode? findValue, GuidArgument? ancestorNodeId, PartId? ancestorDataPartId);
    Task<List<JsonObject>> FindGlobalDataByPartValue(NodeId dataNodeId, PartId findByDataPartId, JsonNode? findValue, GuidArgument? ancestorNodeId, PartId? ancestorDataPartId);
    Task AddOrUpdateProcess(List<Process> processes);
    Task<List<ProcessMetadata>> GetProcessesMetadataAsync();
    Task<Process?> GetProcessAsync(Guid id);
    Task AddOrUpdateGlobalDataDefinition(List<StateMachine> definitions);
    Task<StateMachine?> GetGlobalDataDefinition();
    Task<List<Data>> GetDataForSync();
    Task MarkDataSynced(DateTime syncTime);
    Task AddOrUpdateRangeData(List<Data> data);
    Task AddOrUpdateRangeGlobalData(List<GlobalData> data);
    Task AddOrUpdateProcess(Process process);
    Task RenameProcess(Guid id, string name);
    Task MarkDataSynced(IEnumerable<Guid> ids);
}
