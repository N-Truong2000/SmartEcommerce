namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record LoginCommand(string Email,
                                  string Password) : ICommand<AuthTokenResponse>;

public sealed class LoginCommandHandler(IAuthIdentityProvider authIdentityProvider,
                                        IUsersModuleApi usersModuleApi) : ICommandHandler<LoginCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand request,
                                                        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.NormalizeLower();
        var user = await usersModuleApi.GetUserByEmailAsync(normalizedEmail, cancellationToken);

        if (user is { IsActive: false })
        {
            return AuthErrors.UserInactive;
        }

        var tokenResult = await authIdentityProvider.LoginAsync(
            new AuthLoginModel(normalizedEmail, request.Password),
            cancellationToken);

        if (tokenResult.IsFailure)
        {
            return tokenResult.Error;
        }

        var token = tokenResult.Value;
        return new AuthTokenResponse(
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresIn,
            token.RefreshExpiresIn,
            token.TokenType);
    }
}
