using Dapper;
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
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<bool>(
                "SELECT announcement_read_exists(@user_id, @announcement_id)",
                new { user_id = userId, announcement_id = announcementId });
    }

    public async Task AddAsync(AnnouncementRead announcementRead)
    {
        await _context.AnnouncementReads.AddAsync(announcementRead);
    }


    public async Task<int> CountUnreadAsync(int userId, List<int> announcementIds)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int>(
                "SELECT count_unread_announcements(@user_id, @announcement_ids)",
                new
                {
                    user_id = userId,
                    announcement_ids = announcementIds.ToArray()
                });
    }
}
