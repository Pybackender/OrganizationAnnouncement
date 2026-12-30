using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;


using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount;

public class GetUnreadAnnouncementCountQueryHandler : IRequestHandler<GetUnreadAnnouncementCountQuery, global::OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount.GetUnreadAnnouncementCountQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _announcementRepository;
    private readonly IAnnouncementReadRepository _readRepository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetUnreadAnnouncementCountQueryHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository announcementRepository,
        IAnnouncementReadRepository readRepository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _currentUser = currentUser;
        _announcementRepository = announcementRepository;
        _readRepository = readRepository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount.GetUnreadAnnouncementCountQueryResponse> Handle(GetUnreadAnnouncementCountQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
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
            _currentUser.UserId);

        if (_currentUser.Role == "Admin")
        {
            // Admin can see all announcements.
        }
        else if (_currentUser.Role == "Manager")
        {
            var organizationUnits =
                await _organizationUnitRepository.GetAllAsync();

            var myUnits = organizationUnits
                .Where(unit => unit.ManagerUserId == _currentUser.UserId)
                .ToList();

            var allowedUnitIds = new HashSet<int>();

            foreach (var unit in myUnits)
            {
                allowedUnitIds.Add(unit.Id);

                var descendants = await _organizationUnitRepository
                    .GetDescendantsAsync(unit.Id);

                foreach (var descendant in descendants)
                    allowedUnitIds.Add(descendant.Id);
            }

            announcements = announcements
                .Where(a => allowedUnitIds.Contains(a.OrganizationUnitId))
                .ToList();
        }
        else if (_currentUser.Role == "User")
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
            _currentUser.UserId,
            announcementIds);

        return new GetUnreadAnnouncementCountQueryResponse(unreadCount);
    }
}
