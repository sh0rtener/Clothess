using Clothess.Core.Clothes;
using Microsoft.EntityFrameworkCore;

namespace Clothess.Persistense.EntityFramework.Repositories;

public sealed class ClothesRepository(AppDbContext context) : IClothesRepository
{
    public Task<int> CountAsync(ProductFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Products.AsQueryable();

        if (filter.Colors?.Any() == true)
            query = query.Where(x => filter.Colors.Contains(x.Color));

        if (filter.Genders?.Any() == true)
            query = query.Where(x => filter.Genders.Contains(x.Gender));

        if (filter.Sizes?.Any() == true)
            query = query.Where(x => filter.Sizes.Contains(x.Size));

        if (filter.Types?.Any() == true)
            query = query.Where(x => filter.Types.Contains(x.Type));

        if (filter.CostFrom is not null && filter.CostFrom.Cost > 0)
            query = query.Where(x =>
                x.Cost.Cost >= filter.CostFrom.Cost && x.Cost.Currency == x.Cost.Currency
            );

        if (filter.CostTo?.Cost > 0)
            query = query.Where(x =>
                x.Cost.Cost <= filter.CostTo.Cost && x.Cost.Currency == filter.CostTo.Currency
            );

        if (!filter.ShowEmpty)
            query = query.Where(x => x.Stock > 1);

        if (filter.Name is not null && !string.IsNullOrEmpty(filter.Name))
            query = query.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));

        return query.CountAsync(cancellationToken);
    }

    public async Task CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(product, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetAsync(
        ProductFilter filter,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Products.AsQueryable();

        if (filter.Colors?.Any() == true)
            query = query.Where(x => filter.Colors.Contains(x.Color));

        if (filter.Genders?.Any() == true)
            query = query.Where(x => filter.Genders.Contains(x.Gender));

        if (filter.Sizes?.Any() == true)
            query = query.Where(x => filter.Sizes.Contains(x.Size));

        if (filter.Types?.Any() == true)
            query = query.Where(x => filter.Types.Contains(x.Type));

        if (filter.CostFrom is not null && filter.CostFrom.Cost > 0)
            query = query.Where(x =>
                x.Cost.Cost >= filter.CostFrom.Cost && x.Cost.Currency == x.Cost.Currency
            );

        if (filter.CostTo?.Cost > 0)
            query = query.Where(x =>
                x.Cost.Cost <= filter.CostTo.Cost && x.Cost.Currency == filter.CostTo.Currency
            );

        if (!filter.ShowEmpty)
            query = query.Where(x => x.Stock > 1);

        if (filter.Name is not null && !string.IsNullOrEmpty(filter.Name))
            query = query.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));

        query = query.OrderByDescending(x => x.Id);

        query = query.Skip(filter.Offset).Take(filter.Limit);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        Product product,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.Products.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken
        );

        if (existing is null)
            throw new KeyNotFoundException(nameof(Product));

        context.Entry(existing).CurrentValues.SetValues(product);

        await context.SaveChangesAsync(cancellationToken);
    }
}
