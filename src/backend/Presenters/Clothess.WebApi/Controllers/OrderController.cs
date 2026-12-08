using Clothess.Core;
using Clothess.UseCases;
using Clothess.UseCases.Orders;
using Clothess.UseCases.Orders.CreateOrder;
using Microsoft.AspNetCore.Mvc;

namespace Clothess.WebApi.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrderController(IRequestDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        CreateOrderCommand request,
        CancellationToken cancellationToken = default
    )
    {
        var result = await dispatcher.SendAsync<CreateOrderCommand, Result<OrderDto>>(
            request,
            cancellationToken
        );

        if (result.IsFailure)
        {
            return this.SendBadRequest(result.Error!.ErrorTitle);
        }

        return this.SendOkResult();
    }
}
