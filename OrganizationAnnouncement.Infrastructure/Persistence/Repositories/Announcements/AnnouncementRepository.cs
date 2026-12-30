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
        int userId)
    {
        DateTime? startDate = fromDate.HasValue
            ? DateTime.SpecifyKind(fromDate.Value.Date, DateTimeKind.Utc)
            : null;

        DateTime? endDate = toDate.HasValue
            ? DateTime.SpecifyKind(toDate.Value.Date.AddDays(1), DateTimeKind.Utc)
            : null;

        var connection = _context.Database.GetDbConnection();

        var announcements = await connection.QueryAsync<Announcement>(
            """
            SELECT * FROM get_all_announcements(
                @p_title,
                @p_is_published,
                @p_organization_unit_id,
                @p_from_date,
                @p_to_date,
                @p_is_read,
                @p_user_id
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
                p_user_id = userId
            });

        return announcements.ToList();
    }

    public async Task<Announcement?> GetByIdAsync(int id)
    {
        return await _context.Database.GetDbConnection()
            .QuerySingleOrDefaultAsync<Announcement>(
                "SELECT * FROM get_announcement_by_id(@id)",
                new { id });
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


    public async Task<int> CountByIdAcysn(int organizationUnitId)
    {
        var connection = _context.Database.GetDbConnection();

        return await connection.ExecuteScalarAsync<int>(
            "SELECT get_announcement_count_by_unit(@unit_id)",
            new { unit_id = organizationUnitId }
        );
    }

    public async Task<int> CountIsPublished(int organizationUnitId)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int>(
                "SELECT count_announcements_by_status(@unit_id, @published)",
                new { unit_id = organizationUnitId, published = true });
    }

    public async Task<int> CountUnPublished(int organizationUnitId)
    {
        return await _context.Database.GetDbConnection()
            .ExecuteScalarAsync<int>(
                "SELECT count_announcements_by_status(@unit_id, @published)",
                new { unit_id = organizationUnitId, published = false });
    }
}
