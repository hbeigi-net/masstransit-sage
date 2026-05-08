using Contracts.Commands;
using Contracts.Events;
using MassTransit;
using Orders.Infrastructure.Saga;

namespace OrderSaga.Worker.StateMachine; 



public class OrderStateMachine : MassTransitStateMachine<OrderStateData>
{
	public State Submitted { get; private set; } = null!;
	public State InventoryDone { get; private set; } = null!;
	public State Completed { get; private set; } = null!;
	public State Canceled { get; private set; } = null!;

	public Event<OrderSubmitted> OrderSubmittedEvent { get; private set; } = null!;
	public Event<InventoryReserved> InventoryReservedEvent { get; private set; } = null!;
	public Event<InventoryReservationFailed> InventoryReservationFailedEvent { get; private set; } = null!;
	public Event<PaymentCaptured> PaymentCapturedEvent { get; private set; } = null!;
	public Event<PaymentFailed> PaymentFailedEvent { get; private set; } = null!;

	public Schedule<OrderStateData, PaymentTimeoutExpired> PaymentTimeout { get; private set; } = null!;

	public OrderStateMachine()
	{
		InstanceState(x => x.CurrentState);

		Event(() => OrderSubmittedEvent, x => x.CorrelateById(m => Guid.Parse(m.Message.OrderId)));
		Event(() => InventoryReservedEvent, x => x.CorrelateById(m => Guid.Parse(m.Message.OrderId)));
		Event(() => InventoryReservationFailedEvent, x => x.CorrelateById(m => Guid.Parse(m.Message.OrderId)));
		Event(() => PaymentCapturedEvent, x => x.CorrelateById(m => Guid.Parse(m.Message.OrderId)));
		Event(() => PaymentFailedEvent, x => x.CorrelateById(m => Guid.Parse(m.Message.OrderId)));

		Schedule(() => PaymentTimeout, x => x.PaymentTimeoutTokenId, s =>
		{
			s.Delay = TimeSpan.FromSeconds(60);
			s.Received = e => e.CorrelateById(m => Guid.Parse(m.Message.OrderId));
		});

		Initially(
			When(OrderSubmittedEvent)
				.Then(ctx =>
				{
					ctx.Saga.OrderId = Guid.Parse(ctx.Message.OrderId);
					ctx.Saga.Amount = ctx.Message.TotalAmount;
					ctx.Saga.StartedAtUtc = DateTime.UtcNow;
				})
				.TransitionTo(Submitted)
				.Schedule(PaymentTimeout, ctx => new PaymentTimeoutExpired(){ OrderId = ctx.Message.OrderId })
				.Publish(ctx => new ReserveInventory(){ OrderId = ctx.Message.OrderId})
		);

		During(Submitted,
			When(InventoryReservedEvent)
				.Then(ctx => ctx.Saga.InventoryReserved = true)
				.TransitionTo(InventoryDone)
				.Publish(ctx => new CapturePayment(){ OrderId = ctx.Saga.OrderId.ToString(), Amount = ctx.Saga.Amount }),

			When(InventoryReservationFailedEvent)
				.TransitionTo(Canceled)
				.Publish(ctx => new OrderCanceled(){ OrderId = ctx.Saga.OrderId.ToString(), Reason = "Inventory failed", CancelledAt = DateTime.UtcNow })
				.Finalize()
		);

		During(InventoryDone,
			When(PaymentCapturedEvent)
				.Unschedule(PaymentTimeout)
				.Then(ctx =>
				{
					ctx.Saga.PaymentCaptured = true;
					ctx.Saga.CompletedAtUtc = DateTime.UtcNow;
				})
				.TransitionTo(Completed)
				.Publish(ctx => new OrderCompleted(){ OrderId = ctx.Saga.OrderId.ToString(), CompletedAt = DateTime.UtcNow }),
				// .Finalize() here — keeps the row in DB so temporal history records the Completed state

			When(PaymentFailedEvent)
				.Unschedule(PaymentTimeout)
				.TransitionTo(Canceled)
				.Publish(ctx => new ReleaseInventory(){ OrderId = ctx.Saga.OrderId.ToString(), Reason = "Payment failed" })
				.Publish(ctx => new OrderCanceled(){ OrderId = ctx.Saga.OrderId.ToString(), Reason = "Payment failed", CancelledAt = DateTime.UtcNow })
				.Finalize(),

			When(PaymentTimeout.Received)
				.TransitionTo(Canceled)
				.Publish(ctx => new ReleaseInventory(){ OrderId = ctx.Saga.OrderId.ToString(), Reason = "Payment timeout" })
				.Publish(ctx => new OrderCanceled(){ OrderId = ctx.Saga.OrderId.ToString(), Reason = "Payment timeout", CancelledAt = DateTime.UtcNow })
				.Finalize()
		);

		DuringAny(
			Ignore(PaymentCapturedEvent),
			Ignore(InventoryReservedEvent)
		);

		SetCompletedWhenFinalized(); // only Canceled branches call Finalize — Completed row stays in DB for history
	}
}