using Dapper;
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
        int userId,
        string role)
    {
        DateTime? startDate = fromDate?.Date;

        DateTime? endDate = toDate?.Date.AddDays(1);

        var connection = _context.Database.GetDbConnection();

        var announcements = await connection.QueryAsync<Announcement>(
            """
            SELECT *
            FROM dbo.get_all_announcements(
                @p_title,
                @p_is_published,
                @p_organization_unit_id,
                @p_from_date,
                @p_to_date,
                @p_is_read,
                @p_user_id,
                @p_role
            )
            """,
            new
            {
                p_title = string.IsNullOrWhiteSpace(title) ? null : title,
                p_is_published = isPublished,
                p_organization_unit_id = organizationUnitId,
                p_from_date = startDate,
                p_to_date = endDate,
                p_is_read = isRead,
                p_user_id = userId,
                p_role = role
            });

        return announcements.ToList();
    }

    public async Task<Announcement?> GetByIdAsync(int id)
    {
        return await _context.Announcements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Announcement?> GetByIdWithAccessAsync(
        int id,
        int userId,
        string role)
    {
        return await _context.Database.GetDbConnection()
            .QuerySingleOrDefaultAsync<Announcement>(
                """
                SELECT *
                FROM dbo.get_announcement_by_id_with_access(
                    @id,
                    @user_id,
                    @role
                )
                """,
                new
                {
                    id,
                    user_id = userId,
                    role
                });
    }

    public async Task<Announcement?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Announcements
            .AsTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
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

    public async Task<int> CountAsync(
        int organizationUnitId,
        bool? isPublished,
        int userId,
        string role)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int>(
                """
                SELECT dbo.count_announcements_by_status(
                    @unit_id,
                    @published,
                    @user_id,
                    @role
                )
                """,
                new
                {
                    unit_id = organizationUnitId,
                    published = isPublished,
                    user_id = userId,
                    role
                });
    }
}
