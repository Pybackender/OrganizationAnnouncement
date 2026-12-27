
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;

public class GetUnreadAnnouncementCountQueryHandler
{
    private readonly IAnnouncementRepository _announcementRepository;
    private readonly IAnnouncementReadRepository _readRepository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetUnreadAnnouncementCountQueryHandler(
        IAnnouncementRepository announcementRepository,
        IAnnouncementReadRepository readRepository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _announcementRepository = announcementRepository;
        _readRepository = readRepository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public async Task<GetUnreadAnnouncementCountQueryResponse> HandleAsync(
        GetUnreadAnnouncementCountQuery query)
    {
        var announcements = await _announcementRepository.GetAllAsync(
            null,
            null,
            null,
            null,
            null,
            null,
            query.UserId);

        if (query.Role == "Admin")
        {
            // Admin can see all announcements.
        }
        else if (query.Role == "Manager")
        {
            var organizationUnits =
                await _organizationUnitRepository.GetAllAsync();

            var myUnitIds = organizationUnits
                .Where(unit => unit.ManagerUserId == query.UserId)
                .Select(unit => unit.Id)
                .ToList();

            announcements = announcements
                .Where(announcement =>
                    myUnitIds.Contains(announcement.OrganizationUnitId))
                .ToList();
        }
        else if (query.Role == "User")
        {
            announcements = announcements
                .Where(announcement => announcement.IsPublished)
                .ToList();
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        var announcementIds = announcements
            .Select(announcement => announcement.Id)
            .ToList();

        var unreadCount = await _readRepository.CountUnreadAsync(
            query.UserId,
            announcementIds);

        return new GetUnreadAnnouncementCountQueryResponse(unreadCount);
    }
}
