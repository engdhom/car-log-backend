using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserRepository"/>.
/// </summary>
internal sealed class UserRepository(AppDbContext dbContext) : Repository<User>(dbContext), IUserRepository
{
    /// <inheritdoc />
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        // Served by UX_Users_Email; deleted users are hidden by the query filter
        Set.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
}
