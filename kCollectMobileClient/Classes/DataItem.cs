using System.Text.Json.Nodes;

namespace kCollectMobileClient.Classes;

public class DataItem
{
    public IList<Pair> Values { get; set; }
    public JsonObject JsonObject { get; set; }
}