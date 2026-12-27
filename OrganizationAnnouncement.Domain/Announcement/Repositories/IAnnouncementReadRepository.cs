
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Domain.Announcement.Repositories;

public interface IAnnouncementReadRepository
{
    Task<bool> ExistsAsync(int userId, int announcementId);

    Task AddAsync(AnnouncementRead announcementRead);

    Task<int> CountUnreadAsync(int userId, List<int> announcementIds);
    Task<int> CountAllAsync(int userId, List<int> announcementIds);
}
