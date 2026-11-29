using Clothess.Core;
using Clothess.Core.Clothes;
using Clothess.UseCases;
using Clothess.UseCases.Clothes;
using Clothess.UseCases.Clothes.AddProduct;
using Clothess.UseCases.Clothes.AddStocks;
using Clothess.UseCases.Clothes.GetClothes;
using Clothess.UseCases.Clothes.GetProduct;
using Microsoft.AspNetCore.Mvc;

namespace Clothess.WebApi.Controllers;

[ApiController]
[Route("api/v1/clothes")]
public sealed class ClothesController(IRequestDispatcher dispatcher) : ControllerBase
{
    [HttpGet("all")]
    public async Task<IActionResult> Get(
        [FromQuery] ProductFilter filter,
        CancellationToken cancellationToken
    )
    {
        var result = await dispatcher.SendAsync<GetClothesQuery, IEnumerable<ProductDto>>(
            new GetClothesQuery() { Filter = filter },
            cancellationToken
        );

        return this.SendOkResult(result);
    }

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

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto product, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync<AddProductCommand, Result>(
            new AddProductCommand(product),
            cancellationToken
        );

        if (result.IsFailure && result.Error is not null)
            return this.SendBadRequest(result.Error.ErrorTitle);

        return this.SendOkResult();
    }

    [HttpPatch("stocks")]
    public async Task<IActionResult> AddStocks(
        int clothesId,
        int stocks,
        CancellationToken cancellationToken
    )
    {
        var result = await dispatcher.SendAsync<AddStocksCommand, Result>(
            new AddStocksCommand(clothesId, stocks),
            cancellationToken
        );

        if (result.IsFailure && result.Error is not null)
            return this.SendBadRequest(result.Error.ErrorTitle);

        return this.SendOkResult();
    }
}
