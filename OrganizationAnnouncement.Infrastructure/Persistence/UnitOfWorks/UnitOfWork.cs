using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.Users.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Persistence.UnitOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IAnnouncementRepository Announcements { get; }

    public IAnnouncementReadRepository AnnouncementReads { get; }

    public IOrganizationUnitRepository OrganizationUnits { get; }

    public IUserRepository Users { get; }

    public UnitOfWork(
        AppDbContext context,
        IAnnouncementRepository announcements,
        IAnnouncementReadRepository announcementReads,
        IOrganizationUnitRepository organizationUnits,
        IUserRepository users)
    {
        _context = context;
        Announcements = announcements;
        AnnouncementReads = announcementReads;
        OrganizationUnits = organizationUnits;
        Users = users;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}