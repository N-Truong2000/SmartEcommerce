using Microsoft.AspNetCore.Http;
using SmartEcommerce.Common.Application.Auth;

namespace SmartEcommerce.Common.Infrastructure.Auth;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public string? IdentityId => httpContextAccessor.HttpContext?.User.GetIdentityId();
    public string? Email => httpContextAccessor.HttpContext?.User.GetEmail();
    public string? Username => httpContextAccessor.HttpContext?.User.GetUsername();
    public string? FirstName => httpContextAccessor.HttpContext?.User.GetFirstName();
    public string? LastName => httpContextAccessor.HttpContext?.User.GetLastName();
    public IReadOnlyCollection<string> Roles => httpContextAccessor.HttpContext?.User.GetRoles() ?? [];

    public bool IsInRole(string role) =>
        httpContextAccessor.HttpContext?.User.IsInRole(role) ?? false;
}
