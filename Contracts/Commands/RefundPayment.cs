
namespace Contracts.Commands;

public class RefundPayment
{
    public required string OrderId { get; init; }
    public decimal Amount { get; init; }
    public string Reason { get; init; } = string.Empty;
}