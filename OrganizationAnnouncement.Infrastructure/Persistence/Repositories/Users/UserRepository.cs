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
        return await _context.Users
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Users
            .AnyAsync(user => user.Username == username);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(user => user.Username == username);
    }
}