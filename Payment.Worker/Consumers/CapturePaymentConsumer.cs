

using Contracts.Commands;
using Contracts.Events;
using MassTransit;

namespace Payment.Worker.Consumers;

public class CapturePaymentConsumer : IConsumer<CapturePayment>
{
  public async Task Consume(ConsumeContext<CapturePayment> context)
  {
    // Simulate payment decision
    Console.WriteLine($"Processing payment for OrderId: {context.Message.OrderId}");
    var ok = true;

    await Task.Delay(5000); // Simulate processing time

    if (ok)
    {
      await context.Publish(new PaymentCaptured() { OrderId = context.Message.OrderId, PaidAt = DateTime.UtcNow });
    }
    else
    {
      await context.Publish(new PaymentFailed() { OrderId = context.Message.OrderId, Reason = "Card declined" });
    }
  }
}