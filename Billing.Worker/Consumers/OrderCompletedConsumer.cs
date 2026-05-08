using Contracts.Events;
using MassTransit;

namespace Billing.Worker.Consumers;


public class OrderCompletedConsumer : IConsumer<OrderCompleted>
{
  public Task Consume(ConsumeContext<OrderCompleted> context)
  {
    Console.WriteLine($"Issue invoice for order {context.Message.OrderId}");
    return Task.CompletedTask;
  }
}