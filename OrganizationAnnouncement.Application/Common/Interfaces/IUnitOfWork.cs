using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IAnnouncementRepository Announcements { get; }

    IAnnouncementReadRepository AnnouncementReads { get; }

    IOrganizationUnitRepository OrganizationUnits { get; }

    IUserRepository Users { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}