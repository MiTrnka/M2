using Kodys.Diagram.Data;

namespace kCollectMobileClient.Objects;

public class Process
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required StateMachine StateMachine { get; set; }
}
