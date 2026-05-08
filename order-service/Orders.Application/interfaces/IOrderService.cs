
namespace Orders.Application.Interfaces;

public interface IOrderService
{
    Task<string> SubmitOrderAsync(decimal totalAmount, CancellationToken cancellationToken = default);
}