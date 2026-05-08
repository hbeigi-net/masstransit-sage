
namespace Orders.Domain.Entities;

public class Order
{
    public long Id { get; set; }
    public required string OrderId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Submitted;
}
