using AutoMapper;
using AppEntities = kCollectMobileClient.Objects;
using DbEntities = kCollectMobileClient.Database.Entities;
using ApiEntities = KCollect.Shared.DTO.Mobile.Entities;
using Microsoft.EntityFrameworkCore;
using kCollectMobileClient.Extensions;
using kCollectMobileClient.Objects;
using kCollectMobileClient.Services.Interface;
using System.Text;
using System.Text.Json.Nodes;
using Kodys.Diagram.Data.Parts;
using Kodys.Diagram.Data.Nodes;
using Kodys.StateMachineEngine;
using Kodys.StateMachineEngine.Errors;
using Kodys.Diagram.Data.Nodes.ActionNodes;
using Kodys.Diagram.Data;
using kCollectMobileClient.Database;
using Microsoft.Data.Sqlite;
using Kodys.Diagram.Data.Extensions;
using Kodys.Diagram.Data.Arguments;
using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using KCollect.Shared;
using CommunityToolkit.Mvvm.Messaging;
using kCollectMobileClient.Messaging;

namespace kCollectMobileClient.Services;

public partial class DataService : IDataService
{
    private readonly kCollectClientDbContextFactory dbContextFactory;
    private readonly IMapper mapper;
    private readonly IUserLoginData userLoginData;
    private const string DATA_TABLE = "Data";
    private const string GLOBAL_DATA_TABLE = "GlobalData";

    public DataService(kCollectClientDbContextFactory dbContextFactory, IMapper mapper, IUserLoginData userLoginData)
    {
        this.dbContextFactory = dbContextFactory;
        this.mapper = mapper;
        this.userLoginData = userLoginData;
    }

    public async Task AddOrUpdateProcess(List<Process> processes)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbProcesses = mapper.Map<List<DbEntities.Process>>(processes);
        await dbContext.Processes.SyncRangeAsync(dbProcesses);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddOrUpdateProcess(Process process)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbProcess = mapper.Map<DbEntities.Process>(process);
        var savedProcess = dbContext.Processes.FirstOrDefault(p => p.Id.Equals(dbProcess.Id));
        if (savedProcess is not null)
        {
            savedProcess.Json = dbProcess.Json;
            savedProcess.Name = dbProcess.Name;
        }
        else
        {
            dbContext.Processes.Add(dbProcess);
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task RenameProcess(Guid id, string name)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbProcess = dbContext.Processes.FirstOrDefault(process => process.Id.Equals(id));
        if (dbProcess is not null)
        {
            dbProcess.Name = name;
            await dbContext.SaveChangesAsync();
        }
    }

    public async Task DeleteProcess(Guid id)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var savedProcess = dbContext.Processes.FirstOrDefault(p => p.Id.Equals(id));
        if (savedProcess is not null)
        {
            dbContext.Processes.Remove(savedProcess);
            await dbContext.SaveChangesAsync();
        }
    }

    public async Task<List<ProcessMetadata>> GetProcessesMetadataAsync()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var data = mapper.Map<List<ProcessMetadata>>(dbContext.Processes);
        return data;
    }

    public async Task<Process?> GetProcessAsync(Guid id)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbProcess = await dbContext.Processes.FirstOrDefaultAsync(p => p.Id.Equals(id));
        var process = mapper.Map<Process?>(dbProcess);
        return process;
    }

    public async Task AddOrUpdateGlobalDataDefinition(List<StateMachine> definitions)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbProcesses = mapper.Map<List<DbEntities.GlobalDataDefinition>>(definitions);
        await dbContext.GlobalDataDefinition.SyncRangeAsync(dbProcesses);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddOrUpdateGlobalDefinition(StateMachine definition)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbDefinition = mapper.Map<DbEntities.GlobalDataDefinition>(definition);
        var savedProcess = dbContext.GlobalDataDefinition.FirstOrDefault(p => p.Id.Equals(dbDefinition.Id));
        if (savedProcess is not null)
        {
            savedProcess.Json = dbDefinition.Json;
        }
        else
        {
            dbContext.GlobalDataDefinition.Add(dbDefinition);
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task<StateMachine?> GetGlobalDataDefinition()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dbDefinition = await dbContext.GlobalDataDefinition.FirstOrDefaultAsync();
        var definition= mapper.Map<StateMachine?>(dbDefinition);
        return definition;
    }

    public async Task AddOrUpdateRangeData(List<Objects.Data> data)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var connection = dbContext.Database.GetDbConnection();
        using (var transaction = dbContext.Database.BeginTransaction())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"INSERT OR REPLACE INTO {DATA_TABLE} ({JsonDataConstants.ID}, {JsonDataConstants.DATA_NODE_ID}, Json, SavedUTC) " +
                                  "VALUES (@id, @dataNodeId, jsonb(@jsonString), NULL)";
            command.Parameters.Add(new SqliteParameter("id", DbType.String));
            command.Parameters.Add(new SqliteParameter("dataNodeId", DbType.String));
            command.Parameters.Add(new SqliteParameter("jsonString", DbType.String));
            command.Transaction = transaction.GetDbTransaction();

            foreach (var item in data)
            {
                command.Parameters["id"].Value = item.Id.ToString();
                command.Parameters["dataNodeId"].Value = item.DataNodeId.ToString();
                command.Parameters["jsonString"].Value = item.Json;
                await command.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync();
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task AddOrUpdateRangeGlobalData(List<Objects.GlobalData> data)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var connection = dbContext.Database.GetDbConnection();
        using (var transaction = dbContext.Database.BeginTransaction())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"INSERT OR REPLACE INTO {GLOBAL_DATA_TABLE} ({JsonDataConstants.ID}, {JsonDataConstants.DATA_NODE_ID}, Json) " +
                                  "VALUES (@id, @dataNodeId, jsonb(@jsonString))";
            command.Parameters.Add(new SqliteParameter("id", DbType.String));
            command.Parameters.Add(new SqliteParameter("dataNodeId", DbType.String));
            command.Parameters.Add(new SqliteParameter("jsonString", DbType.String));
            command.Transaction = transaction.GetDbTransaction();

            foreach (var item in data)
            {
                command.Parameters["id"].Value = item.Id.ToString();
                command.Parameters["dataNodeId"].Value = item.DataNodeId.ToString();
                command.Parameters["jsonString"].Value = item.Json;
                await command.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync();
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task AddOrUpdateData(JsonObject jsonObject) => await AddOrUpdateDataToTable(jsonObject, DATA_TABLE);
    //public async Task AddOrUpdateGlobalData(JsonObject jsonObject) => await AddOrUpdateDataToTable(jsonObject, GLOBAL_DATA_TABLE);
    private async Task AddOrUpdateDataToTable(JsonObject jsonObject, string table)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var utcNow = DateTime.UtcNow;
        jsonObject[JsonDataConstants.SAVED_UTC] = utcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        var data = jsonObject.ParseData();
        data.SavedUTC = utcNow;
        var idParameter = new SqliteParameter("id", data.Id.ToString());
        var dataNodeIdParameter = new SqliteParameter("dataNodeId", data.DataNodeId.ToString());
        var jsonParameter = new SqliteParameter("jsonString", data.Json);
        /*
            This SQL statement inserts a new row into '{table}' with the given values.
            - If the 'Id' already exists, it performs an UPDATE instead.
            - If any of the columns ({JsonDataConstants.DATA_NODE_ID} or Json) have changed, it sets 'IsNewOrModified' to TRUE.
            - If no changes were made to {JsonDataConstants.DATA_NODE_ID} or Json, it retains the original 'IsNewOrModified' value 
              from the attempted INSERT (excluded.IsNewOrModified).
            - This ensures that new or modified records are marked correctly while preserving the flag 
              if no actual update was necessary.
        */
        var savedUtcParameter = new SqliteParameter("savedUtc", data.SavedUTC.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
        var _ = dbContext.Database.ExecuteSqlRaw(
            $"INSERT OR REPLACE INTO {table} ({JsonDataConstants.ID}, {JsonDataConstants.DATA_NODE_ID}, Json, SavedUTC) " +
            $"VALUES (@id, @dataNodeId, jsonb(@jsonString), @savedUtc) " +
            $"ON CONFLICT({JsonDataConstants.ID}) DO UPDATE " +
            $"SET {JsonDataConstants.DATA_NODE_ID} = excluded.{JsonDataConstants.DATA_NODE_ID}," +
            $"    Json = excluded.Json," +
            $"    SavedUTC = (" +
            $"        CASE" +
            $"            WHEN {JsonDataConstants.DATA_NODE_ID} IS DISTINCT FROM excluded.{JsonDataConstants.DATA_NODE_ID} " +
            $"                OR Json IS DISTINCT FROM excluded.Json " +
            $"            THEN @savedUtc" +
            $"            ELSE excluded.SavedUTC" +
            $"        END" +
            $");",
            idParameter,
            dataNodeIdParameter,
            jsonParameter,
            savedUtcParameter);
        await dbContext.SaveChangesAsync();
        WeakReferenceMessenger.Default.Send(new DataUpdatedInClientMessage([data]));
    }
    public async Task<List<JsonObject>> FindData(NodeId dataNodeId) => await FindDataInTable(dataNodeId, DATA_TABLE);
    public async Task<List<JsonObject>> FindGlobalData(NodeId dataNodeId) => await FindDataInTable(dataNodeId, GLOBAL_DATA_TABLE);
    private async Task<List<JsonObject>> FindDataInTable(NodeId dataNodeId, string table)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dataNodeIdParameter = new SqliteParameter("dataNodeId", dataNodeId.Value.ToString());
        var queryData = await dbContext.Database.SqlQueryRaw<string>($"SELECT json(Json) FROM {table} WHERE json_extract(Json, '$.{JsonDataConstants.DATA_NODE_ID}') = @dataNodeId;", dataNodeIdParameter).ToListAsync();
        return [.. queryData.Select(d => JsonNode.Parse(d)?.AsObject())];
    }
    public async Task<List<JsonObject>> FindData(NodeId dataNodeId, NodeId ancestorId, PartId ancestorDataPartId) => await FindDataInTable(dataNodeId, ancestorId, ancestorDataPartId, DATA_TABLE);
    public async Task<List<JsonObject>> FindGlobalData(NodeId dataNodeId, NodeId ancestorId, PartId ancestorDataPartId) => await FindDataInTable(dataNodeId, ancestorId, ancestorDataPartId, GLOBAL_DATA_TABLE);
    private async Task<List<JsonObject>> FindDataInTable(NodeId dataNodeId, NodeId ancestorId, PartId ancestorDataPartId, string table)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var dataNodeIdParameter = new SqliteParameter("dataNodeId", dataNodeId.Value.ToString());
        var ancestorIdParameter = new SqliteParameter("ancestorId", ancestorId.Value.ToString());
        var ancestorDataPartIdParameter = new SqliteParameter("ancestorDataPartId", ancestorDataPartId.Value.ToString());
        var queryData = await dbContext.Database.SqlQueryRaw<string>($"SELECT json(Json) FROM {table} WHERE json_extract(Json, '$.{JsonDataConstants.DATA_NODE_ID}') = @dataNodeId AND json_extract(Json, '$.AncestorId') = @ancestorId AND json_extract(Json, '$.AncestorDataPartId') = @ancestorDataPartId;",
            dataNodeIdParameter,
            ancestorIdParameter,
            ancestorDataPartIdParameter).ToListAsync();
        return [.. queryData.Select(d => JsonNode.Parse(d)?.AsObject())];
    }
    public async Task<List<JsonObject>> FindDataByPartValue(NodeId dataNodeId, PartId findByDataPartId, JsonNode? findValue, GuidArgument? ancestorNodeId, PartId? ancestorDataPartId)
    {
        if (findValue is null) return [];
        return await FindDataByPartValueInTable(dataNodeId, findByDataPartId, findValue, ancestorNodeId, ancestorDataPartId, DATA_TABLE);
    }
    public async Task<List<JsonObject>> FindGlobalDataByPartValue(NodeId dataNodeId, PartId findByDataPartId, JsonNode? findValue, GuidArgument? ancestorNodeId, PartId? ancestorDataPartId)
    {
        if (findValue is null) return [];
        return await FindDataByPartValueInTable(dataNodeId, findByDataPartId, findValue, ancestorNodeId, ancestorDataPartId, GLOBAL_DATA_TABLE);
    }
    private async Task<List<JsonObject>> FindDataByPartValueInTable(NodeId dataNodeId, PartId findByDataPartId, JsonNode findValue, GuidArgument? ancestorNodeId, PartId? ancestorDataPartId, string table)
    {
        async Task<List<string>> GetSqlWhereFilter<T>(kCollectClientDbContext dbContext, T value)
        {
            var findByDataPartIdString = findByDataPartId.Value.ToString();
            var dataNodeIdParameter = new SqliteParameter("dataNodeId", dataNodeId.Value.ToString());
            var findValueParameter = new SqliteParameter("findValue", value);
            if (ancestorNodeId is null || ancestorDataPartId is null)
            {
                return await dbContext.Database.SqlQueryRaw<string>($"SELECT json(Json) FROM {table} WHERE json_extract(Json, '$.{JsonDataConstants.DATA_NODE_ID}') = @dataNodeId AND json_extract(Json, '$.{findByDataPartIdString}') = @findValue;", dataNodeIdParameter, findValueParameter).ToListAsync();
            }
            var ancestorIdParameter = new SqliteParameter("ancestorId", ancestorNodeId.Value.ToString());
            var ancestorDataPartIdParameter = new SqliteParameter("ancestorDataPartId", ancestorDataPartId.Value.ToString());
            return await dbContext.Database.SqlQueryRaw<string>($"SELECT json(Json) FROM {table} WHERE json_extract(Json, '$.{JsonDataConstants.DATA_NODE_ID}') = @dataNodeId AND json_extract(Json, '$.{findByDataPartIdString}') = @findValue AND json_extract(Json, '$.AncestorId') = @ancestorId AND json_extract(Json, '$.AncestorDataPartId') = @ancestorDataPartId;",
                dataNodeIdParameter,
                findValueParameter,
                ancestorIdParameter,
                ancestorDataPartIdParameter).ToListAsync();
        }

        using var dbContext = dbContextFactory.CreateDbContext();
        List<string> queryData;
        if (findValue.AsValue().TryGetValue<string>(out var s))
        {
            queryData = await GetSqlWhereFilter(dbContext, s);
        }
        else if (findValue.AsValue().TryGetValue<int>(out var i))
        {
            queryData = await GetSqlWhereFilter(dbContext, i);
        }
        else if (findValue.AsValue().TryGetValue<bool>(out var b))
        {
            queryData = await GetSqlWhereFilter(dbContext, b);
        }
        else if (findValue.AsValue().TryGetValue<DateTime>(out var dt))
        {
            queryData = await GetSqlWhereFilter(dbContext, dt.ToString("yyyy-MM-ddTHH:mm:sszzz"));
        }
        else if (findValue.AsValue().TryGetValue<Guid>(out var g))
        {
            queryData = await GetSqlWhereFilter(dbContext, g.ToString());
        }
        else if (findValue.AsValue().TryGetValue<decimal>(out var de))
        {
            throw new NotImplementedException(); // TODO: decimal not working because of serializer that save decimal to number instead of text
        }
        else if (findValue.AsValue().TryGetValue<float>(out var f))
        {
            queryData = await GetSqlWhereFilter(dbContext, f);
        }
        else if (findValue.AsValue().TryGetValue<double>(out var dou))
        {
            queryData = await GetSqlWhereFilter(dbContext, dou);
        }
        else
        {
            throw new NotImplementedException();
        }
        return [.. queryData.Select(d => JsonNode.Parse(d)?.AsObject())];
    }
    
    class QueryResponse
    {
        public string Id { get; set; }
        public string DataNodeId { get; set; }
        public string Json { get; set; }
        public string SavedUTC { get; set; }
    }
    public async Task<List<Data>> GetDataForSync()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var queryData = await dbContext.Database.SqlQueryRaw<QueryResponse>($"SELECT {JsonDataConstants.ID}, {JsonDataConstants.DATA_NODE_ID}, json_set(json(Json), '$.SavedUTC', SavedUTC) AS Json, SavedUTC FROM {DATA_TABLE} WHERE SavedUTC IS NOT NULL").ToListAsync();
        return [.. queryData.Select(d => new Data { Id = Guid.Parse(d.Id), DataNodeId = Guid.Parse(d.DataNodeId), Json = d.Json, SavedUTC = DateTime.Parse(d.SavedUTC) })];
    }

    public async Task MarkDataSynced(IEnumerable<Guid> ids)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var connection = dbContext.Database.GetDbConnection();
        using (var transaction = dbContext.Database.BeginTransaction())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"UPDATE {DATA_TABLE} SET SavedUTC = NULL WHERE {JsonDataConstants.ID} = @id";
            command.Parameters.Add(new SqliteParameter("id", DbType.String));
            command.Transaction = transaction.GetDbTransaction();

            foreach (var id in ids)
            {
                command.Parameters["id"].Value = id.ToString();
                await command.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync();
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task MarkDataSynced(DateTime syncTime)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var syncTimeParamter = new SqliteParameter("syncTime", syncTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
        await dbContext.Database.ExecuteSqlRawAsync($"UPDATE {DATA_TABLE} SET SavedUTC = NULL WHERE SavedUTC <= @syncTime", syncTimeParamter);
        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveData(Guid id) => await RemoveDataInTable(id, DATA_TABLE);
    public async Task RemoveGlobalData(Guid id) => await RemoveDataInTable(id, GLOBAL_DATA_TABLE);
    private async Task RemoveDataInTable(Guid id, string table)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var idParameter = new SqliteParameter("id", id.ToString());
        await dbContext.Database.ExecuteSqlRawAsync($"DELETE FROM {table} WHERE {JsonDataConstants.ID} = @id", idParameter);
        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveData(IEnumerable<Guid> ids) => await RemoveDataInTable(ids, DATA_TABLE);
    public async Task RemoveGlobalData(IEnumerable<Guid> ids) => await RemoveDataInTable(ids, GLOBAL_DATA_TABLE);
    private async Task RemoveDataInTable(IEnumerable<Guid> ids, string table)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var connection = dbContext.Database.GetDbConnection();
        using (var transaction = dbContext.Database.BeginTransaction())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"DELETE FROM {table} WHERE {JsonDataConstants.ID} = @id";
            command.Parameters.Add(new SqliteParameter("id", DbType.String));
            command.Transaction = transaction.GetDbTransaction();

            foreach (var id in ids)
            {
                command.Parameters["id"].Value = id.ToString();
                await command.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync();
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task PruneAllAsync()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        var sb = new StringBuilder("PRAGMA foreign_keys = OFF;\n");  // Disable foreign_keys check while deleting all data
        foreach (var et in new[] {
            dbContext.Sounds.EntityType,
            dbContext.Processes.EntityType,
            dbContext.GlobalDataDefinition.EntityType,
            dbContext.Data.EntityType,
            dbContext.GlobalData.EntityType,
        })
        {
            var tableName = et.GetTableName();
            if (!string.IsNullOrEmpty(tableName)) sb.Append($"DELETE FROM {tableName};\n");
        }
        sb.Append("PRAGMA foreign_keys = ON;\n");  // Reenable foreign_keys check
        await dbContext.Database.ExecuteSqlRawAsync(sb.ToString());
        await dbContext.SaveChangesAsync();
    }
}

public partial class DataService : IPersistantDataStorage
{
    public async Task<Result<IList<JsonObject>, AdvanceError>> FindData(ActionDataNode actionDataNode, DataNode dataDefinition, StateMachine process)
    {
        if (actionDataNode.FindByPartId is null) return Result<IList<JsonObject>, AdvanceError>.CreateOk([]);
        if (actionDataNode.FindByPart is not ICreateJsonNode createJsonNode) return new NotImplementedError { Description = $"FindByPart not implements ICreateJsonNode interface" }.IntoResult<IList<JsonObject>>();
        if (actionDataNode.FindByPartId is null) return new ActionProcessError { Description = "Missing FindByPartId" }.IntoResult<IList<JsonObject>>();
        GuidArgument? ancestorId = null;
        PartId? ancestorDataPartId = null;
        var ancestorPort = actionDataNode.GetAncestorReferencePort();
        if (ancestorPort is not null)
        {
            var ancestor = process.Links.FirstOrDefault(link => link.Destination.Equals(ancestorPort.Id))?.Source?.BelongsTo(process);
            ancestorId = (ancestor as ActionDataNode)?.IdPart?.Value;
            ancestorDataPartId = process.Links.FirstOrDefault(link => link.Destination.Equals(dataDefinition.GetInReferencePort().Id))?.Source?.BelongsToPart(process)?.Id;
        }
        var jsonNode = await FindDataByPartValue(dataDefinition.Id, actionDataNode.FindByPartId, createJsonNode.CreateJsonNode(), ancestorId, ancestorDataPartId);
        return Result<IList<JsonObject>, AdvanceError>.CreateOk(jsonNode);
    }

    public async Task<Result<IList<JsonObject>, AdvanceError>> FindGlobalData(ActionGlobalDataNode actionGlobalDataNode, DataNode dataDefinition, StateMachine process)
    {
        if (actionGlobalDataNode.FindByPart is not ICreateJsonNode createJsonNode) return new NotImplementedError { Description = $"FindByPart not implements ICreateJsonNode interface" }.IntoResult<IList<JsonObject>>();
        if (actionGlobalDataNode.FindByPartId is null) return new ActionProcessError { Description = "Missing FindByPartId" }.IntoResult<IList<JsonObject>>();
        GuidArgument? ancestorId = null;
        PartId? ancestorDataPartId = null;
        var ancestorPort = actionGlobalDataNode.GetAncestorReferencePort();
        if (ancestorPort is not null)
        {
            var ancestor = process.Links.FirstOrDefault(link => link.Destination.Equals(ancestorPort.Id))?.Source?.BelongsTo(process);
            ancestorId = (ancestor as ActionDataSelectionNode)?.IdPart?.Value;
            ancestorDataPartId = process.Links.FirstOrDefault(link => link.Destination.Equals(dataDefinition.GetInReferencePort()))?.Source?.BelongsToPart(process)?.Id;
        }
        var jsonObject = await FindGlobalDataByPartValue(dataDefinition.Id, actionGlobalDataNode.FindByPartId, createJsonNode.CreateJsonNode(), ancestorId, ancestorDataPartId);
        return Result<IList<JsonObject>, AdvanceError>.CreateOk(jsonObject);
    }

    public async Task<Result<AdvanceError>> Save(ActionDataNode dataNode, StateMachine process)
    {
        var jsonObjectResult = IPersistantDataStorage.CreateJsonObject(dataNode, process, userLoginData.UserId);
        if (jsonObjectResult.IsError) return jsonObjectResult.Error.IntoResult();
        try
        {
            await AddOrUpdateData(jsonObjectResult.Value);
        }
        catch(ArgumentException ex)
        {
            return new ActionProcessError { Description = ex.Message}.IntoResult();
        }
        return Result<AdvanceError>.CreateOk();
    }
}