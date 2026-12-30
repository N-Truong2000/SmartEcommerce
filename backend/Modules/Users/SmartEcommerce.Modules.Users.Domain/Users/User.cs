namespace SmartEcommerce.Modules.Users.Domain.Users;

public sealed class User : BaseEntity
{
    private User()
    {
    }

    public string IdentityId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public static Result<User> Create(string identityId,
                                      string email,
                                      string firstName,
                                      string lastName,
                                      DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(identityId))
        {
            return UserErrors.InvalidIdentityId;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return UserErrors.InvalidEmail;
        }

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            return UserErrors.InvalidName;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            IdentityId = identityId.Trim(),
            Email = email.NormalizeLower(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            IsActive = true,
            CreatedAtUtc = createdAtUtc
        };

        user.Raise(new UserRegisteredDomainEvent(user.Id, user.IdentityId, user.Email, user.FirstName, user.LastName));
        return user;
    }

    public Result UpdateProfile(string firstName,
                                string lastName,
                                DateTimeOffset updatedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            return Result.Failure(UserErrors.InvalidName);
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdatedAtUtc = updatedAtUtc;

        return Result.Success();
    }
}
