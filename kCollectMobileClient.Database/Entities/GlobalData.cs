namespace kCollectMobileClient.Database.Entities;

public class GlobalData
{
    [SQLite.PrimaryKey]
    public Guid Id { get; set; }
    public Guid DataNodeId { get; set; }
    public byte[] Json { get; set; } = [];
}