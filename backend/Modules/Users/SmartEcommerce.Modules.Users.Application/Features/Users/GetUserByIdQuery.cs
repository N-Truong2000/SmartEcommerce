namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserResponse>;

public sealed class GetUserByIdQueryHandler(IUsersDbContext dbContext,
                                            ICacheService cacheService) : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request,
                                                   CancellationToken cancellationToken)
    {
        var cacheKey = UserMapping.UserByIdCacheKey(request.Id);
        var cached = await cacheService.GetAsync<UserResponse>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user is null)
            return UserErrors.NotFound(request.Id);

        var response = user.ToResponse([]);
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }
}
