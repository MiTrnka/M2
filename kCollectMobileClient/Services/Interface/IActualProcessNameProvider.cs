using System.ComponentModel;

namespace kCollectMobileClient.Services.Interface;

public interface IActualProcessNameProvider : INotifyPropertyChanged
{
    string ProcessName { get; }
    void ResetName();
    void SetName(string name);
}
