using Contracts.Commands;
using Contracts.Events;
using MassTransit;

namespace Inventory.Worker.Consumers;

public class ReserveInventoryConsumer : IConsumer<ReserveInventory>
{
  public async Task Consume(ConsumeContext<ReserveInventory> context)
  {
    // Simulate inventory decision
    var ok = true;
    Console.WriteLine($"Received ReserveInventory command for OrderId: {context.Message.OrderId}, ItemId: {context.Message.OrderId}, ");
    if (ok)
    {
      await context.Publish(new InventoryReserved() { OrderId = context.Message.OrderId, ReseredAt = DateTime.UtcNow });
    }
    else
    {
      await context.Publish(new InventoryReservationFailed() { OrderId = context.Message.OrderId, Reason = "Out of stock" });
    }
  }
}