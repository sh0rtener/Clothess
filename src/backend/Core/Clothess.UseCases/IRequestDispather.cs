namespace Clothess.UseCases;

public interface IRequestDispatcher
{
    Task SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default)
        where TRequest : IRequest;
    Task<TResult> SendAsync<TRequest, TResult>(
        TRequest request,
        CancellationToken cancellationToken = default
    )
        where TRequest : IRequest<TResult>;
}
