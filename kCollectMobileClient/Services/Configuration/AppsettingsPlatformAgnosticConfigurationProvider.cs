using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.FileProviders;

namespace kCollectMobileClient.Services.Configuration;

internal class AppsettingsPlatformAgnosticConfigurationProvider : IPlatformAgnosticConfigurationProvider
{
    public IConfigurationSource GetConfigurationSource()
    {
        return new JsonConfigurationSource()
        {
            FileProvider = new EmbeddedFileProvider(typeof(AppsettingsPlatformAgnosticConfigurationProvider).Assembly),
            Path = "appsettings.json",
            Optional = false,
            ReloadOnChange = false
        };
    }

    public IConfigurationSource GetLocalConfigurationSource()
    {
        return new JsonConfigurationSource()
        {
            FileProvider = new EmbeddedFileProvider(typeof(AppsettingsPlatformAgnosticConfigurationProvider).Assembly),
            Path = "appsettings.local.json",
            Optional = true,
            ReloadOnChange = false
        };
    }
}
