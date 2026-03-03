namespace kCollectMobileClient.Database.Entities;

public class Process
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Json { get; set; }
}