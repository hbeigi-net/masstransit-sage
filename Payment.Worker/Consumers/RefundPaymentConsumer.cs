using Contracts.Commands;
using MassTransit;

namespace Payment.Worker.Consumers;


public class RefundPaymentConsumer : IConsumer<RefundPayment>
{

  public Task Consume(ConsumeContext<RefundPayment> context)
  {
    Console.WriteLine($"Refund requested for order {context.Message.OrderId}, reason: {context.Message.Reason}");
    return Task.CompletedTask;
  }
}