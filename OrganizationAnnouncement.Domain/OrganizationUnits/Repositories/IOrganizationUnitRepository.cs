using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
namespace OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

public interface IOrganizationUnitRepository
{
    Task<List<OrganizationUnit>> GetAllAsync();

    Task<OrganizationUnit?> GetByIdAsync(int Id);

    Task<List<OrganizationUnit>> GetChildrenAsync(int parentId);
    
    Task<List<OrganizationUnit>> GetDescendantsAsync(int parentId);

    Task AddAsync(OrganizationUnit organizationUnit);


    Task UpdateAsync(OrganizationUnit organizationUnit);

    Task DeleteAsync(OrganizationUnit organizationUnit);

    Task<List<OrganizationUnit>> GetByManagerIdAsync(int managerUserId);

    Task<bool> IsUnitManagedByUserAsync(int Id, int managerUserId);
}