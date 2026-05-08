using MassTransit;

namespace Orders.Infrastructure.Saga;

public class OrderStateData : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = string.Empty;

    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }

    public bool InventoryReserved { get; set; }
    public bool PaymentCaptured { get; set; }

    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? CanceledAtUtc { get; set; }

    // Token for scheduled timeout event so it can be canceled if payment arrives
    public Guid? PaymentTimeoutTokenId { get; set; }
}
