using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAllAnnouncements;

public class GetAllAnnouncementsQueryHandler : IRequestHandler<GetAllAnnouncementsQuery, GetAllAnnouncementsQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetAllAnnouncementsQueryHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _currentUser = currentUser;
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public Task<GetAllAnnouncementsQueryResponse> Handle(
        GetAllAnnouncementsQuery query,
        CancellationToken cancellationToken)
    {
        return HandleAsync(query);
    }

    public async Task<GetAllAnnouncementsQueryResponse> HandleAsync(
        GetAllAnnouncementsQuery query)
    {
        if (query.FromDate.HasValue &&
            query.ToDate.HasValue &&
            query.FromDate.Value.Date > query.ToDate.Value.Date)
        {
            throw new BadRequestException("Invalid date range");
        }

        var result = await _repository.GetAllAsync(
            query.Title,
            query.IsPublished,
            query.OrganizationUnitId,
            query.FromDate,
            query.ToDate,
            query.IsRead,
            _currentUser.UserId);

        if (_currentUser.Role == "Admin")
        {
            // Admin can see all announcements.
        }
        else if (_currentUser.Role == "Manager")
        {
            var organizationUnits =
                await _organizationUnitRepository.GetAllAsync();

            var accessibleUnitIds = new HashSet<int>();

            var myUnits = organizationUnits
                .Where(unit => unit.ManagerUserId == _currentUser.UserId)
                .ToList();

            foreach (var unit in myUnits)
            {
                accessibleUnitIds.Add(unit.Id);

                var descendants =
                    await _organizationUnitRepository.GetDescendantsAsync(unit.Id);

                foreach (var descendant in descendants)
                    accessibleUnitIds.Add(descendant.Id);
            }

            result = result
                .Where(announcement =>
                    accessibleUnitIds.Contains(announcement.OrganizationUnitId))
                .ToList();
        }
        else if (_currentUser.Role == "User")
        {
            result = result
                .Where(announcement => announcement.IsPublished)
                .ToList();
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        return new GetAllAnnouncementsQueryResponse(
            result.Select(announcement => new AnnouncementDto
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Content = announcement.Content,
                CreatedAt = announcement.CreatedAt,
                IsPublished = announcement.IsPublished,
                UserId = announcement.UserId,
                OrganizationUnitId = announcement.OrganizationUnitId
            }).ToList());
    }
}
