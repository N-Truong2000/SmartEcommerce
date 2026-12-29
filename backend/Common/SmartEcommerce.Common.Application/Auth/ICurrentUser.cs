namespace SmartEcommerce.Common.Application.Auth;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    string? IdentityId { get; }
    string? Email { get; }
    string? Username { get; }
    string? FirstName { get; }
    string? LastName { get; }
    IReadOnlyCollection<string> Roles { get; }
    bool IsInRole(string role);
}
