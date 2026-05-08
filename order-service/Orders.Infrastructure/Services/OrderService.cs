
using Contracts.Events;
using MassTransit;
using Orders.Application.Interfaces;
using Orders.Domain.Entities;
using Orders.Infrastructure.Persistence;

namespace Orders.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly OrdersDbContext _db;
    private readonly IPublishEndpoint _publish;

    public OrderService(OrdersDbContext db, IPublishEndpoint publish)
    {
        _db = db;
        _publish = publish;
    }

    public async Task<string> SubmitOrderAsync(decimal totalAmount, CancellationToken cancellationToken = default)
    {
        var orderId = Guid.NewGuid().ToString();

        var order = new Order
        {
            OrderId = orderId,
            TotalAmount = totalAmount,
            CreatedAtUtc = DateTime.UtcNow,
            Status = OrderStatus.Submitted
        };

        _db.Orders.Add(order);

        // With bus outbox enabled, this publish is not sent immediately.
        // It is written to OutboxMessage in same EF transaction.

        var message = new OrderSubmitted
        {
            OrderId = orderId,
            // Customer id is not yet part of the current submit API.
            CustomerId = "unknown",
            TotalAmount = totalAmount,
            SubmittedAt = DateTime.UtcNow
        };

        await _publish.Publish(message, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);

        return orderId;
    }
}