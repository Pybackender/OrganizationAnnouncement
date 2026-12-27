using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Announcements.Queries;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAllAnnouncements;

public class GetAllAnnouncementsQueryHandler
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetAllAnnouncementsQueryHandler(
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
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
                .Where(p => p.ManagerUserId == query.UserId)
                .Select(p => p.Id)
                .ToList();

            result = result
                .Where(p => myUnitIds.Contains(p.OrganizationUnitId))
                .ToList();
        }
        else if (query.Role == "User")
        {
            result = result
                .Where(p => p.IsPublished)
                .ToList();
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        return new GetAllAnnouncementsQueryResponse(result.Select(p => new AnnouncementDto
        {
            Id = p.Id,
            Title = p.Title,
            Content = p.Content,
            CreatedAt = p.CreatedAt,
            IsPublished = p.IsPublished,
            UserId = p.UserId,
            OrganizationUnitId = p.OrganizationUnitId
        }).ToList());
    }
}
