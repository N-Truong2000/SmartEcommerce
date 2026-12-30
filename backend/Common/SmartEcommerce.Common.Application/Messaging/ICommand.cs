namespace SmartEcommerce.Common.Application.Messaging;

<<<<<<< HEAD
public interface ICommand : IRequest<Result>, IBaseCommand;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;

public interface IBaseCommand;
=======
public interface ICommand;

public interface ICommand<TResponse>;
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
