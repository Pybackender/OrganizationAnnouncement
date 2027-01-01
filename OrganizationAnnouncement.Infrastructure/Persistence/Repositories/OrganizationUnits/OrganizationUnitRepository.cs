using Dapper;
using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories.OrganizationUnits;

public class OrganizationUnitRepository : IOrganizationUnitRepository
{
    private readonly AppDbContext _context;

    public OrganizationUnitRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<List<OrganizationUnit>> GetAllAsync()
    {
        var connection = _context.Database.GetDbConnection();

        var units = await connection.QueryAsync<OrganizationUnit>(
            "SELECT * FROM dbo.get_all_organization_units()");

        return units.ToList();
    }

    public async Task<OrganizationUnit?> GetByIdAsync(int id)
    {
        var connection = _context.Database.GetDbConnection();

        return await connection.QuerySingleOrDefaultAsync<OrganizationUnit>(
            "SELECT * FROM dbo.get_organization_unit_by_id(@p_id)",
            new { p_id = id });
    }

    public async Task<List<OrganizationUnit>> GetDescendantsAsync(int parentId)
    {
        var connection = _context.Database.GetDbConnection();

        var units = await connection.QueryAsync<OrganizationUnit>(
            "SELECT * FROM dbo.get_organization_unit_descendants(@p_parent_id)",
            new { p_parent_id = parentId });

        return units.ToList();
    }

    public async Task AddAsync(OrganizationUnit organizationUnit)
    {
        await _context.OrganizationUnits.AddAsync(organizationUnit);
    }

    public async Task<List<OrganizationUnit>> GetByManagerIdAsync(int managerUserId)
    {
        var connection = _context.Database.GetDbConnection();

        var units = await connection.QueryAsync<OrganizationUnit>(
            "SELECT * FROM dbo.get_organization_units_by_manager(@p_manager_id)",
            new { p_manager_id = managerUserId });

        return units.ToList();
    }

    public async Task<bool> IsUnitManagedByUserAsync(
        int organizationUnitId,
        int managerUserId)
    {
        var connection = _context.Database.GetDbConnection();

        return await connection.ExecuteScalarAsync<bool>(
            "SELECT dbo.is_unit_managed_by_user(@p_unit_id, @p_manager_id)",
            new
            {
                p_unit_id = organizationUnitId,
                p_manager_id = managerUserId
            });
    }
}
