using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Clothess.UseCases;

public static class RequestDispatcherExtensions
{
    public static IServiceCollection RegisterDispatherFromAssembly(
        this IServiceCollection services,
        Assembly[] assemblies
    )
    {
        var types = assemblies
            .SelectMany(x => x.GetTypes())
            .Where(t => t.IsAbstract == false && t.IsInterface == false);

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces()
                .Where(i =>
                    i.IsGenericType
                    && (
                        i.GetGenericTypeDefinition() == typeof(IRequestHandler<>)
                        || i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)
                    )
                );

            foreach (var handlerInterface in interfaces)
            {
                services.AddTransient(handlerInterface, type);
            }
        }

        return services;
    }
}

public sealed class RequestDispatcher : IRequestDispatcher
{
    private readonly IServiceProvider _services;

    public RequestDispatcher(IServiceProvider services)
    {
        _services = services;
    }

    public async Task SendAsync<TRequest>(
        TRequest request,
        CancellationToken cancellationToken = default
    )
        where TRequest : IRequest
    {
        var handler = _services.GetRequiredService<IRequestHandler<TRequest>>();
        await handler.HandleAsync(request, cancellationToken);
    }

    public async Task<TResult> SendAsync<TRequest, TResult>(
        TRequest request,
        CancellationToken cancellationToken = default
    )
        where TRequest : IRequest<TResult>
    {
        var handler = _services.GetRequiredService<IRequestHandler<TRequest, TResult>>();
        return await handler.HandleAsync(request, cancellationToken);
    }
}
