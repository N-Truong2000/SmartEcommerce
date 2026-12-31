namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(320);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}

public sealed class AuthorizationCodeLoginRequestValidator : AbstractValidator<AuthorizationCodeLoginRequest>
{
    public AuthorizationCodeLoginRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(2048);

        RuleFor(x => x.RedirectUri)
            .NotEmpty()
            .MaximumLength(2048)
            .Must(BeValidHttpUri)
            .WithMessage("RedirectUri must be a valid HTTP or HTTPS absolute URL.");

        RuleFor(x => x.CodeVerifier)
            .Length(43, 128)
            .When(x => x.CodeVerifier.IsNotNullOrWhiteSpace());
    }

    private static bool BeValidHttpUri(string? uri) =>
        Uri.TryCreate(uri, UriKind.Absolute, out var parsed) &&
        (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps);
}

public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty();
    }
}
