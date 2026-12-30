namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record LogoutCommand(string RefreshToken) : ICommand;

public sealed class LogoutCommandHandler(IAuthIdentityProvider authIdentityProvider) : ICommandHandler<LogoutCommand>
{
    public Task<Result> Handle(LogoutCommand request,
                               CancellationToken cancellationToken) =>
        authIdentityProvider.LogoutAsync(request.RefreshToken.Trim(), cancellationToken);
}
