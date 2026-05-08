
namespace Contracts.Events;

public class OrderCompleted
{
    public required string OrderId { get; init; }
    public DateTime CompletedAt { get; init; }
}