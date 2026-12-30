namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserResponse>;

<<<<<<< HEAD
public sealed class GetUserByIdQueryHandler(
    IUsersDbContext dbContext,
    ICacheService cacheService) : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
=======
public sealed class GetUserByIdQueryHandler(IUsersDbContext dbContext,
                                            ICacheService cacheService) : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request,
                                                   CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        var cacheKey = UserMapping.UserByIdCacheKey(request.Id);
        var cached = await cacheService.GetAsync<UserResponse>(cacheKey, cancellationToken);
        if (cached is not null)
<<<<<<< HEAD
        {
            return cached;
        }
=======
            return cached;
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user is null)
<<<<<<< HEAD
        {
            return UserErrors.NotFound(request.Id);
        }
=======
            return UserErrors.NotFound(request.Id);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)

        var response = user.ToResponse([]);
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }
}
