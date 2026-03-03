namespace kCollectMobileClient.Objects;

public class Data
{
    public Guid Id { get; set; }
    public Guid DataNodeId { get; set; }
    public DateTime? SavedUTC { get; set; }
    public required string Json { get; set; }
}
