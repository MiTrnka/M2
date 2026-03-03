using kCollectMobileClient.Common;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.Services;

internal class ParameterStorage : IParameterStorage
{
    private readonly Dictionary<string, object> _parameters;
    public ParameterStorage()
    {
        _parameters = [];
    }

    public void AddOrReplace<T>(ParameterStorageKeys key, T parameter)
    {
        _parameters[key.ToString()] = parameter ?? throw new ArgumentNullException(nameof(parameter));
    }

    public void Clear()
    {
        _parameters.Clear();
    }

    public T Get<T>(ParameterStorageKeys key)
    {
        if (_parameters.TryGetValue(key.ToString(), out var parameter))
        {
            return parameter is T typedParameter
                ? typedParameter
                : throw new ArgumentException($"Parameter is different type '{parameter.GetType()}'");
        }
        else
        {
            throw new KeyNotFoundException(key.ToString());
        }
    }

    public T GetAndRemove<T>(ParameterStorageKeys key)
    {
        var parameter = Get<T>(key);
        Remove(key);
        return parameter;
    }

    public bool Remove(ParameterStorageKeys key)
    {
        return _parameters.Remove(key.ToString());
    }
}
