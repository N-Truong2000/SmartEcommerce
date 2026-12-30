namespace SmartEcommerce.Common.Application.Messaging;

<<<<<<< HEAD
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>;
=======
public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task<Result> Handle(TCommand request,
                        CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> Handle(TCommand request,
                                   CancellationToken cancellationToken);
}
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
