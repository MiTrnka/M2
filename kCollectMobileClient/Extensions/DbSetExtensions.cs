using Microsoft.EntityFrameworkCore;
using DbEntities = kCollectMobileClient.Database.Entities;

namespace kCollectMobileClient.Extensions;

internal static class DbSetExtensions
{
    public static async Task SyncRangeAsync(this DbSet<DbEntities.Process> dbSet, IEnumerable<DbEntities.Process> values)
    {
        var dbItemsToUpdate = values.Join(dbSet, i => i.Id, i => i.Id, (newValue, oldValue) => new { newValue, oldValue }).ToList();
        var dbItemsToUpdateIds = dbItemsToUpdate.Select(file => file.oldValue.Id).ToHashSet();
        var dbItemsToAdd = values.Except(dbItemsToUpdate.Select(a => a.newValue)).ToList();
        var dbItemsToDelete = dbSet.Where(a => !dbItemsToUpdateIds.Contains(a.Id));
        dbSet.RemoveRange(dbItemsToDelete);
        dbSet.AddRange(dbItemsToAdd);
        foreach (var item in dbItemsToUpdate)
        {
            item.oldValue.Name = item.newValue.Name;
            item.oldValue.Json = item.newValue.Json;
        }
    }

    public static async Task SyncRangeAsync(this DbSet<DbEntities.GlobalDataDefinition> dbSet, IEnumerable<DbEntities.GlobalDataDefinition> values)
    {
        var dbItemsToUpdate = values.Join(dbSet, i => i.Id, i => i.Id, (newValue, oldValue) => new { newValue, oldValue }).ToList();
        var dbItemsToUpdateIds = dbItemsToUpdate.Select(file => file.oldValue.Id).ToHashSet();
        var dbItemsToAdd = values.Except(dbItemsToUpdate.Select(a => a.newValue)).ToList();
        var dbItemsToDelete = dbSet.Where(a => !dbItemsToUpdateIds.Contains(a.Id));
        dbSet.RemoveRange(dbItemsToDelete);
        dbSet.AddRange(dbItemsToAdd);
        foreach (var item in dbItemsToUpdate)
        {
            item.oldValue.Json = item.newValue.Json;
        }
    }

    public static async Task AddOrUpdateRangeData(this DbSet<DbEntities.Data> dbSet, IEnumerable<DbEntities.Data> values)
    {
        var dbItemsToUpdate = values.Join(dbSet, i => i.Id, i => i.Id, (newValue, oldValue) => new { newValue, oldValue }).ToList();
        var dbItemsToUpdateIds = dbItemsToUpdate.Select(file => file.oldValue.Id).ToHashSet();
        var dbItemsToAdd = values.Except(dbItemsToUpdate.Select(a => a.newValue)).ToList();
        dbSet.AddRange(dbItemsToAdd);
        foreach (var item in dbItemsToUpdate)
        {
            item.oldValue.DataNodeId = item.newValue.DataNodeId;
            item.oldValue.Json = item.newValue.Json;
            item.oldValue.SavedUTC = null;
        }
    }
}
