using Kodys.Diagram.Data;
using System.Text.Json;

namespace kCollectMobileClient.Services;

static class Serializator
{
    static JsonSerializerOptions options = new JsonSerializerOptions
    {
        TypeInfoResolver = new AllDerivedPolymorphismResolver(),
    };

    public static T? Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, options);
    public static string Serialize<T>(T data) => JsonSerializer.Serialize(data, options);
}
