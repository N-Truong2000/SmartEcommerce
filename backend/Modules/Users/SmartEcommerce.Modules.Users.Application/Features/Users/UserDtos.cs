namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed record UserResponse(Guid Id,
                                  string IdentityId,
                                  string Email,
                                  string FirstName,
                                  string LastName,
                                  bool IsActive,
                                  IReadOnlyCollection<string> Roles,
                                  DateTimeOffset CreatedAtUtc,
                                  DateTimeOffset? UpdatedAtUtc);

public sealed record RegisterUserRequest(string Email,
                                         string Password,
                                         string FirstName,
                                         string LastName);

public sealed record UpdateUserProfileRequest(string FirstName,
                                              string LastName);
