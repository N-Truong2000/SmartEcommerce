namespace SmartEcommerce.Modules.Users.Application.Features.Users;

internal static class UserMapping
{
    public static string UserByIdCacheKey(Guid id) => $"users:{id}";

<<<<<<< HEAD
    public static UserResponse ToResponse(this User user, IReadOnlyCollection<string> roles) => new(
=======
    public static UserResponse ToResponse(this User user,
                                          IReadOnlyCollection<string> roles) => new(
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        user.Id,
        user.IdentityId,
        user.Email,
        user.FirstName,
        user.LastName,
        user.IsActive,
        roles,
        user.CreatedAtUtc,
        user.UpdatedAtUtc);
}
