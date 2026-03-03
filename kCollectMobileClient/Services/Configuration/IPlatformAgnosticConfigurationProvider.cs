using Microsoft.Extensions.Configuration;

namespace kCollectMobileClient.Services.Configuration;

public interface IPlatformAgnosticConfigurationProvider
{
    IConfigurationSource GetConfigurationSource();
    IConfigurationSource GetLocalConfigurationSource();
}
