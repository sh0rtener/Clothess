using System.Net.Http.Headers;
using System.Text;
using Clothess.Core;
using Clothess.Core.Clothes;
using Clothess.UseCases;
using Clothess.UseCases.Clothes;
using Clothess.UseCases.Clothes.AddProduct;
using Clothess.UseCases.Clothes.AddStocks;
using Clothess.UseCases.Clothes.GetClothes;
using Clothess.UseCases.Clothes.GetClothesCount;
using Clothess.UseCases.Clothes.GetProduct;
using Microsoft.AspNetCore.Mvc;

namespace Clothess.WebApi.Controllers;

[ApiController]
[Route("api/v1/clothes")]
public sealed class ClothesController(IRequestDispatcher dispatcher, IConfiguration configuration)
    : ControllerBase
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

    [HttpGet("all/count")]
    public async Task<IActionResult> GetCount(
        [FromQuery] ProductFilter filter,
        CancellationToken cancellationToken
    )
    {
        var result = await dispatcher.SendAsync<GetClothesCountQuery, int>(
            new GetClothesCountQuery() { Filter = filter },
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

    [HttpGet("image")]
    public async Task<IActionResult> GetImage(
        string name,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var client = new HttpClient();

            var username = configuration["Fileserver:Username"];
            var password = configuration["Fileserver:Password"];
            var fUrl = configuration["Fileserver:Url"];

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{username}:{password}")
            );

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic",
                credentials
            );

            var url = $"{fUrl}{Uri.EscapeDataString(name)}";
            var response = await client.GetAsync(
                url,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode);

            var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            var contentType =
                response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";

            return File(content, contentType);
        }
        catch
        {
            return this.NotFound();
        }
    }
}
