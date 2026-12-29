using SmartEcommerce.Common.Domain.Results;

namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public interface IUserService
{
    Task<Result<UserResponse>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> GetCurrentUserAsync(CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> UpdateCurrentUserProfileAsync(UpdateUserProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
