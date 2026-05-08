
namespace Contracts.Events;

public class PaymentTimeoutExpired
{
    public required string OrderId { get; init; }
    
}