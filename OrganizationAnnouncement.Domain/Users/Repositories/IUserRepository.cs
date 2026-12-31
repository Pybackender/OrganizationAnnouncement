using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.Users.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);

    Task<int?> GetOrganizationUnitIdAsync(int userId);

    Task AddAsync(User user);

    Task<bool> ExistsByUsernameAsync(string username);

    Task<User?> GetByUsernameAsync(string username);
}
