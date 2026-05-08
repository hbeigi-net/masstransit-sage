
namespace Contracts.Events;

public class InventoryReservationFailed
{
    public required string OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public DateTime FailedAt { get; init; }
}