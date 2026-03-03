using Microsoft.EntityFrameworkCore;
using kCollectMobileClient.Database;

namespace kCollectMobileClient.Services;

public class kCollectClientDbContextFactory
{
    private string connectionString = string.Empty;
    private bool isInitialized;

    public kCollectClientDbContextFactory()
    {

    }

    public async Task InitAsync(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentNullException(nameof(connectionString));
        }
        else
        {
            this.connectionString = connectionString;

            using (var context = new kCollectClientDbContext(connectionString))
            {
                await context.Database.MigrateAsync();
            }

            isInitialized = true;
        }
    }

    public kCollectClientDbContext CreateDbContext() => isInitialized ? new kCollectClientDbContext(connectionString) : throw new InvalidOperationException("Factory not initialized, call Init first");

}
