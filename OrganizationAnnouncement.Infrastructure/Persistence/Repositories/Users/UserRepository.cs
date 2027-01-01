using Dapper;
using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Users.Entities;
using OrganizationAnnouncement.Domain.Users.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Users;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Database.GetDbConnection()
            .QuerySingleOrDefaultAsync<User>(
                "SELECT * FROM dbo.get_user_by_id(@p_id)",
                new { p_id = id });
    }

    public async Task<int?> GetOrganizationUnitIdAsync(int userId)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int?>(
                """
                SELECT "OrganizationUnitId"
                FROM "Users"
                WHERE "Id" = @userId
                """,
                new { userId });
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<bool>(
                "SELECT dbo.exists_user_by_username(@p_username)",
                new { p_username = username });
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Database.GetDbConnection()
            .QuerySingleOrDefaultAsync<User>(
                "SELECT * FROM dbo.get_user_by_username(@p_username)",
                new { p_username = username });
    }
}
