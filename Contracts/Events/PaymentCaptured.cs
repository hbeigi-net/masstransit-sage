
namespace Contracts.Events;

public class PaymentCaptured
{
    public required string OrderId { get; init; }

    public decimal Amount { get; init; }

    public DateTime PaidAt { get; init; }
}