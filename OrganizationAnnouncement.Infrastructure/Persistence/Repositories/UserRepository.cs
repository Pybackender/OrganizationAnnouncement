using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Users;
using OrganizationAnnouncement.Domain.Users.Entities;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<User?> GetByIdAsync(int Id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(p => p.Id == Id);
        return user;


    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Users.AnyAsync(p => p.Username == username);

    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        var user = await _context.Users.FirstOrDefaultAsync(p => p.Username == username);
        return user;
    }
}