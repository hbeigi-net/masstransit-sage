using Contracts.Events;
using MassTransit;
namespace Inventory.Worker.Consumers; 

public class ReleaseInventoryConsumer : IConsumer<ReleaseInventory>
{
	public Task Consume(ConsumeContext<ReleaseInventory> context)
	{
		Console.WriteLine($"Inventory released for order {context.Message.OrderId}. Reason: {context.Message.Reason}");
		return Task.CompletedTask;
	}
}