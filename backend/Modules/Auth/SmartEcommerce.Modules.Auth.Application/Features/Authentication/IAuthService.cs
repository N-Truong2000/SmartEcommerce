using SmartEcommerce.Common.Domain.Results;

namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public interface IAuthService
{
    Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);
}
