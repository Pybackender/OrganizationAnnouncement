
using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Announcements;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly AppDbContext _context;

    public AnnouncementRepository(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<List<Announcement>> GetAllAsync(
        string? title,
        bool? isPublished,
        int? organizationUnitId,
        DateTime? fromDate,
        DateTime? toDate,
        bool? isRead,
        int userId)
    {
        var query = _context.Announcements.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(announcement => announcement.Title.Contains(title));

        if (isPublished.HasValue)
            query = query.Where(announcement => announcement.IsPublished == isPublished.Value);

        if (organizationUnitId.HasValue)
            query = query.Where(announcement => announcement.OrganizationUnitId == organizationUnitId.Value);

        if (fromDate.HasValue)
        {
            var startDate = DateTime.SpecifyKind(
                fromDate.Value.Date,
                DateTimeKind.Utc);

            query = query.Where(announcement => announcement.CreatedAt >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = DateTime.SpecifyKind(
                toDate.Value.Date.AddDays(1),
                DateTimeKind.Utc);

            query = query.Where(announcement => announcement.CreatedAt < endDate);
        }

        if (isRead.HasValue)
        {
            if (isRead.Value)
            {
                query = query.Where(announcement =>
                    announcement.AnnouncementReads.Any(read =>
                        read.UserId == userId));
            }
            else
            {
                query = query.Where(announcement =>
                    !announcement.AnnouncementReads.Any(read =>
                        read.UserId == userId));
            }
        }

        return await query.ToListAsync();
    }

    public async Task<Announcement?> GetByIdAsync(int id)
    {
        return await _context.Announcements
            .FirstOrDefaultAsync(announcement => announcement.Id == id);
    }

    public async Task AddAsync(Announcement announcement)
    {
        await _context.Announcements.AddAsync(announcement);
    }


    public Task DeleteAsync(Announcement announcement)
    {
        _context.Announcements.Remove(announcement);
        return Task.CompletedTask;
    }


}
