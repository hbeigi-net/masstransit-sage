
namespace Contracts.Events;

public class OrderCanceled
{
    public required string OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public required DateTime CancelledAt { get; init; }
}