using Microsoft.Extensions.Configuration;

namespace kCollectMobileClient.Services.Configuration;

public interface IPlatformSpecificConfigurationProvider
{
    IConfigurationSource GetConfigurationSource();
}
