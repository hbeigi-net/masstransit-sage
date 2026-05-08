
namespace Contracts.Events;

public class OrderSubmitted
{
    public required string OrderId { get; init; }
    public required string CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public DateTime SubmittedAt { get; init; }
}