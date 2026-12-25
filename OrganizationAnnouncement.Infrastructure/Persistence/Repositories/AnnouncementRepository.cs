using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly AppDbContext _context;

    public AnnouncementRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<List<Announcement>> GetAllAsync(string? title, bool? isPublished, int? OrganizationUnitId, DateTime? fromDate, DateTime? toDate)
    {
        var result = _context.Announcements.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            result = result.Where(p => p.Title.Contains(title));
        }
        if (isPublished.HasValue)
        {
            result = result.Where(p => p.IsPublished == isPublished.Value);
        }
        if (OrganizationUnitId.HasValue)
        {
            result = result.Where(p => p.OrganizationUnitId == OrganizationUnitId.Value);
        }
        if (fromDate.HasValue)
        {
            var startDate = DateTime.SpecifyKind(
                fromDate.Value.Date,
                DateTimeKind.Utc);

            result = result.Where(p => p.CreatedAt >= startDate);
        }
        if (toDate.HasValue)
        {
            var endDate = DateTime.SpecifyKind(
                toDate.Value.Date.AddDays(1),
                DateTimeKind.Utc);

            result = result.Where(p => p.CreatedAt < endDate);
        }

        return await result.ToListAsync();
    }

    public async Task<Announcement?> GetByIdAsync(int Id)
    {
        var result = await _context.Announcements.FirstOrDefaultAsync(p => p.Id == Id);
        return result;
    }

    public async Task AddAsync(Announcement announcement)
    {
        await _context.Announcements.AddAsync(announcement);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Announcement announcement)
    {
        _context.Announcements.Update(announcement);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var announcement = await _context.Announcements
            .FirstOrDefaultAsync(p => p.Id == id);

        if (announcement == null)
            return;

        _context.Announcements.Remove(announcement);

        await _context.SaveChangesAsync();
    }

}