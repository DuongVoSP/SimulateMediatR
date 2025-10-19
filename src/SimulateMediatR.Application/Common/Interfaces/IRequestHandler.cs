using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Application.Common;

namespace SimulateMediatR.Application.Common.Interfaces;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken = default);
}

public interface IRequestHandler<in TRequest> : IRequestHandler<TRequest, Unit>
    where TRequest : IRequest<Unit>
{
}
