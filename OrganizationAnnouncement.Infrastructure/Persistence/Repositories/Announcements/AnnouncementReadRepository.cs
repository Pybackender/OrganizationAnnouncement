using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Announcements;

public class AnnouncementReadRepository : IAnnouncementReadRepository
{
    private readonly AppDbContext _context;

    public AnnouncementReadRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(int userId, int announcementId)
    {
        return await _context.AnnouncementReads
            .AnyAsync(x =>
                x.UserId == userId &&
                x.AnnouncementId == announcementId);
    }

    public async Task AddAsync(AnnouncementRead announcementRead)
    {
        await _context.AnnouncementReads.AddAsync(announcementRead);
    }


    public async Task<int> CountUnreadAsync(int userId, List<int> announcementIds)
    {
        return await _context.Announcements
            .Where(announcement =>
                announcementIds.Contains(announcement.Id) &&
                !announcement.AnnouncementReads.Any(read =>
                    read.UserId == userId))
            .CountAsync();
    }

}