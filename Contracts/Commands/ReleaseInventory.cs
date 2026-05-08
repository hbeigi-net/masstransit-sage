
namespace Contracts.Events;

public class ReleaseInventory
{
    public required string OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
}