 using Microsoft.Extensions.Configuration;

namespace kCollectMobileClient.Services.Configuration;

internal static class ConfigurationRegistrationExtensions
{
    public static void AddConfiguration(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IConfiguration>((serviceProvider) =>
        {
            var configurationBuilder = new ConfigurationBuilder();
            var platformAgnosticConfiguration = serviceProvider.GetService<IPlatformAgnosticConfigurationProvider>();
            if (platformAgnosticConfiguration is not null)
            {
                configurationBuilder.Add(platformAgnosticConfiguration.GetConfigurationSource());
                configurationBuilder.Add(platformAgnosticConfiguration.GetLocalConfigurationSource());
            }

            var platformSpecificConfiguration = serviceProvider.GetService<IPlatformSpecificConfigurationProvider>();
            if (platformSpecificConfiguration is not null)
            {
                configurationBuilder.Add(platformSpecificConfiguration.GetConfigurationSource());
            }

            return configurationBuilder.Build();
        });
    }
}
