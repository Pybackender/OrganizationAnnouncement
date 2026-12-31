using AnnouncementEntity = OrganizationAnnouncement.Domain.Announcement.Entities.Announcement;

namespace OrganizationAnnouncement.Domain.Announcement.Repositories;

public interface IAnnouncementRepository
{
    Task<List<AnnouncementEntity>> GetAllAsync(
    string? title,
    bool? isPublished,
    int? organizationUnitId,
    DateTime? fromDate,
    DateTime? toDate,
    bool? isRead,
    int userId,
        string role);

    Task<AnnouncementEntity?> GetByIdAsync(int id);

    Task<AnnouncementEntity?> GetByIdForUpdateAsync(int id);

    Task<AnnouncementEntity?> GetByIdWithAccessAsync(
        int id,
        int userId,
        string role);

    Task AddAsync(AnnouncementEntity announcement);


    Task DeleteAsync(AnnouncementEntity announcement);

    Task<int> CountAsync(
        int organizationUnitId,
        bool? isPublished,
        int userId,
        string role);

}
