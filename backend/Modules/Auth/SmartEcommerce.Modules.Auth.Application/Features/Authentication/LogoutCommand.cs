namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

<<<<<<< HEAD
public sealed record LogoutCommand(
    string RefreshToken) : ICommand;

public sealed class LogoutCommandHandler(
    IAuthIdentityProvider authIdentityProvider) : ICommandHandler<LogoutCommand>
{
    public Task<Result> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken) =>
=======
public sealed record LogoutCommand(string RefreshToken) : ICommand;

public sealed class LogoutCommandHandler(IAuthIdentityProvider authIdentityProvider) : ICommandHandler<LogoutCommand>
{
    public Task<Result> Handle(LogoutCommand request,
                               CancellationToken cancellationToken) =>
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        authIdentityProvider.LogoutAsync(request.RefreshToken.Trim(), cancellationToken);
}
