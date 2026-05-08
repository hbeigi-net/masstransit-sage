
namespace Contracts.Commands;

public class CapturePayment
{
    public required string OrderId { get; init; }
    public decimal Amount { get; init; }
}