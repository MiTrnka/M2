using kCollectMobileClient.Common;

namespace kCollectMobileClient.Services.Interface;

public interface IParameterStorage
{
    void AddOrReplace<T>(ParameterStorageKeys key, T parameter);
    bool Remove(ParameterStorageKeys key);
    void Clear();
    T Get<T>(ParameterStorageKeys key);
    T GetAndRemove<T>(ParameterStorageKeys key);
}
