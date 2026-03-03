using Kodys.Diagram.Data.Nodes;
using System.Text.Json.Nodes;

namespace kCollectMobileClient.Classes;

public class SelectDataParameter
{
    public IList<JsonObject> Data { get; }
    public DataNode DataDefinition { get; }

    public SelectDataParameter(IList<JsonObject> Data, DataNode DataDefinition)
    {
        this.Data = Data;
        this.DataDefinition = DataDefinition;
    }
}