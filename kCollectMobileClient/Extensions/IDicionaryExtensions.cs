namespace kCollectMobileClient.Extensions;

internal static class IDicionaryExtensions
{
    public static TValue? GetValue<TValue> (this IDictionary<string, object> dictionary, string key)
    {
        if (dictionary?.ContainsKey(key) ?? false && dictionary[key] is TValue)
        {
            return (TValue)dictionary[key];
        }
        return default;
    }
}
