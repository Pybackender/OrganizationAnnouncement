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
        return await _context.OrganizationUnits.ToListAsync();
    }

    public async Task<OrganizationUnit?> GetByIdAsync(int id)
    {
        return await _context.OrganizationUnits
            .FirstOrDefaultAsync(unit => unit.Id == id);
    }

    public async Task<List<OrganizationUnit>> GetDescendantsAsync(int parentId)
    {
        var allUnits = await _context.OrganizationUnits.ToListAsync();

        var childrenLookup = allUnits
            .Where(unit => unit.ParentId.HasValue)
            .GroupBy(unit => unit.ParentId.GetValueOrDefault())
            .ToDictionary(group => group.Key, group => group.ToList());

        var result = new List<OrganizationUnit>();
        var queue = new Queue<int>();
        var visited = new HashSet<int> { parentId };

        queue.Enqueue(parentId);

        while (queue.Count > 0)
        {
            var currentId = queue.Dequeue();

            if (!childrenLookup.TryGetValue(currentId, out var children))
                continue;

            foreach (var child in children)
            {
                if (!visited.Add(child.Id))
                    continue;

                result.Add(child);
                queue.Enqueue(child.Id);
            }
        }

        return result;
    }

    public async Task AddAsync(OrganizationUnit organizationUnit)
    {
        await _context.OrganizationUnits.AddAsync(organizationUnit);
    }

    public async Task<List<OrganizationUnit>> GetByManagerIdAsync(int managerUserId)
    {
        return await _context.OrganizationUnits
            .Where(unit => unit.ManagerUserId == managerUserId)
            .ToListAsync();
    }

    public async Task<bool> IsUnitManagedByUserAsync(
        int organizationUnitId,
        int managerUserId)
    {
        var units = await _context.OrganizationUnits.ToListAsync();

        var visited = new HashSet<int>();

        var currentId = organizationUnitId;

        while (visited.Add(currentId))
        {
            var unit = units.FirstOrDefault(u => u.Id == currentId);

            if (unit == null)
                return false;

            if (unit.ManagerUserId == managerUserId)
                return true;

            if (!unit.ParentId.HasValue)
                return false;

            currentId = unit.ParentId.Value;
        }

        return false;
    }
}
