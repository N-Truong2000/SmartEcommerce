namespace SmartEcommerce.Common.Application.Messaging;

<<<<<<< HEAD
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
=======
public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> Handle(TQuery request,
                                   CancellationToken cancellationToken);
}
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
