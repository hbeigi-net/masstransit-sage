
namespace Contracts.Events;

public class PaymentFailed
{
    public required string OrderId { get; init; }
    public required string Reason { get; init; }
    public DateTime FailedAt { get; init; }
}