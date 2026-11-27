using Clothess.UseCases;
using Clothess.UseCases.Clothes;
using Clothess.UseCases.Clothes.GetProduct;
using Microsoft.AspNetCore.Mvc;

namespace Clothess.WebApi.Controllers;

[ApiController]
[Route("api/v1/clothes")]
public sealed class ClothesController(IRequestDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync<GetProductQuery, ProductDto?>(
            new GetProductQuery() { Id = id },
            cancellationToken
        );

        if (result is null)
            return this.SendNotFound();

        return this.SendOkResult(result);
    }
}
