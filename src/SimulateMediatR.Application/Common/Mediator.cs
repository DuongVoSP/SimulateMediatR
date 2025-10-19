using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Application.Common.Interfaces;

namespace SimulateMediatR.Application.Common;

public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = (dynamic)_serviceProvider.GetRequiredService(handlerType);
        return await handler.Handle((dynamic)request, cancellationToken);
    }

    public async Task Send(IRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(Unit));
        var handler = (dynamic)_serviceProvider.GetRequiredService(handlerType);
        await handler.Handle((dynamic)request, cancellationToken);
    }
}
