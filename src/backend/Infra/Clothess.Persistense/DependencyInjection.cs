using Clothess.Core;
using Clothess.Core.Clothes;
using Clothess.Core.Orders;
using Clothess.Persistense.EntityFramework;
using Clothess.Persistense.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Clothess.Persistense;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistense(
        this IServiceCollection services,
        DbOptions options
    )
    {
        services.AddDbContext<AppDbContext>(x => x.UseNpgsql(options.ConnectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClothesRepository, ClothesRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
