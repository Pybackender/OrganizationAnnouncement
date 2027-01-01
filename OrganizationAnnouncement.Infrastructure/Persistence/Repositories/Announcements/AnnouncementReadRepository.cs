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
            "SELECT dbo.announcement_read_exists(@user_id, @announcement_id)",
            new
            {
                user_id = userId,
                announcement_id = announcementId
            });
}

    public async Task AddAsync(AnnouncementRead announcementRead)
    {
        await _context.AnnouncementReads.AddAsync(announcementRead);
    }


    public async Task<int> CountUnreadAsync(int userId, string role)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int>(
                "SELECT dbo.count_unread_announcements(@user_id, @role)",
                new
                {
                    user_id = userId,
                    role
                });
    }
}
