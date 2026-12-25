using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using Microsoft.EntityFrameworkCore;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories;

public class OrganizationUnitRepository : IOrganizationUnitRepository
{
    private readonly AppDbContext _context;

    public OrganizationUnitRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<List<OrganizationUnit>> GetAllAsync()
    {
        return await _context.OrganizationUnits.ToListAsync();

    }
    public async Task<OrganizationUnit?> GetByIdAsync(int Id)
    {
        var util = await _context.OrganizationUnits.FirstOrDefaultAsync(p => p.Id == Id);

        return util;
    }
    public async Task<List<OrganizationUnit>> GetChildrenAsync(int parentId)
    {
        return await _context.OrganizationUnits
            .Where(p => p.ParentId == parentId)
            .ToListAsync();
    }
    public async Task<List<OrganizationUnit>> GetDescendantsAsync(int parentId)
    {
        return await _context.OrganizationUnits
        .Where(p => p.ParentId == parentId)
        .ToListAsync();
    }

    public async Task AddAsync(OrganizationUnit organizationUnit)
    {
        await _context.OrganizationUnits.AddAsync(organizationUnit);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(OrganizationUnit organizationUnit)
    {
        _context.OrganizationUnits.Update(organizationUnit);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OrganizationUnit organizationUnit)
    {
        _context.OrganizationUnits.Remove(organizationUnit);
        await _context.SaveChangesAsync();
    }

    public async Task<List<OrganizationUnit>> GetByManagerIdAsync(int managerUserId)
    {
        var manager =await _context.OrganizationUnits
        .Where(p => p.ManagerUserId == managerUserId)
        .ToListAsync();
        return manager;
    }

    public async Task<bool> IsUnitManagedByUserAsync(int Id, int managerUserId)
    {
        var manager = await _context.OrganizationUnits.AnyAsync(p => p.Id == Id && p.ManagerUserId == managerUserId);
        return manager;
    }
}