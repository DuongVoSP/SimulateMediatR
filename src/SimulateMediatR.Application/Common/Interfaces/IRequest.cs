using SimulateMediatR.Application.Common;

namespace SimulateMediatR.Application.Common.Interfaces;

public interface IRequest<out TResponse>
{
}

public interface IRequest : IRequest<Unit>
{
}
