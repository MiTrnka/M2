using KCollect.Shared;
using System.Text.Json.Nodes;

namespace kCollectMobileClient.Extensions;

internal static class JsonObjectExtensions
{
    public static Objects.Data ParseData(this JsonObject jsonObject)
    {
        if (!jsonObject.TryGetPropertyValue(JsonDataConstants.ID, out var idNode) || idNode is null) throw new ArgumentException("Json object NOT contains Id property");
        if (!jsonObject.TryGetPropertyValue(JsonDataConstants.DATA_NODE_ID, out var dataNodeIdNode) || dataNodeIdNode is null) throw new ArgumentException("Json object NOT contains DataNodeId property");
        return new Objects.Data
        {
            Id = idNode.GetValue<Guid>(),
            DataNodeId = dataNodeIdNode.GetValue<Guid>(),
            Json = jsonObject.ToJsonString()
        };
    } 
}
