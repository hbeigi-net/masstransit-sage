
namespace Contracts.Events;

public class InventoryReserved
{
    public required string OrderId { get; init; }
    public DateTime ReseredAt { get; init; }
}