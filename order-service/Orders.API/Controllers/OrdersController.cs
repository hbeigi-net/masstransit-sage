
using Microsoft.AspNetCore.Mvc;
using Orders.Application.Interfaces;

namespace Orders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
  private readonly IOrderService _orderService;

  public OrdersController(IOrderService service)
  {
    _orderService = service;
  }

  [HttpPost]
  public async Task<IActionResult> Submit([FromBody] SubmitOrderRequest request, CancellationToken ct)
  {
    var orderId = await _orderService.SubmitOrderAsync(request.TotalAmount, ct);
    return Accepted(new { OrderId = orderId });
  }
}

public record SubmitOrderRequest(decimal TotalAmount);