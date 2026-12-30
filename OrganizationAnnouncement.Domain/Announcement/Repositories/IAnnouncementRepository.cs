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
    int userId);

    Task<AnnouncementEntity?> GetByIdAsync(int id);

    Task AddAsync(AnnouncementEntity announcement);


    Task DeleteAsync(AnnouncementEntity announcement);

    Task<int> CountByIdAcysn(int organizationUnitId);

    Task<int> CountIsPublished(int organizationUnitId);

    Task<int> CountUnPublished(int organizationUnitId);

}
