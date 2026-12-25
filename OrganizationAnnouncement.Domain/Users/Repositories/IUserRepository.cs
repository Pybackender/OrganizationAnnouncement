using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.Users;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int Id);

    Task AddAsync(User user);
    Task<bool> ExistsByUsernameAsync(string username);

    Task<User?> GetByUsernameAsync(string username);

}