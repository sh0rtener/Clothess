using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Clothess.UseCases;

public static class DependencyInjection
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IRequestDispatcher, RequestDispatcher>();
        services.RegisterDispatherFromAssembly([Assembly.GetExecutingAssembly()]);

        return services;
    }
}
