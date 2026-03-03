namespace kCollectMobileClient.Database.Entities;

public class Data
{
    [SQLite.PrimaryKey]
    public Guid Id { get; set; }
    public Guid DataNodeId { get; set; }
    public byte[] Json { get; set; } = [];
    public DateTime? SavedUTC { get; set; }
}