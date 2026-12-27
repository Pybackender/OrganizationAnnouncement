using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Announcements.Queries;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById;

public class GetAnnouncementByIdQueryHandler
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetAnnouncementByIdQueryHandler(
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public async Task<GetAnnouncementByIdQueryResponse> HandleAsync(
        GetAnnouncementByIdQuery query)
    {
        var result = await _repository.GetByIdAsync(query.Id);

        if (result == null)
            throw new NotFoundException("Announcement not found");

        if (query.Role == "Admin")
        {
            // Admin can see all announcements.
        }
        else if (query.Role == "Manager")
        {
            var organizationUnit =
                await _organizationUnitRepository.GetByIdAsync(
                    result.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            if (organizationUnit.ManagerUserId != query.UserId)
                throw new ForbiddenException("Access denied");
        }
        else if (query.Role == "User")
        {
            if (!result.IsPublished)
            {
                throw new ForbiddenException(
                    "Announcement is not published");
            }
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        return new GetAnnouncementByIdQueryResponse
        {
            Id = result.Id,
            Title = result.Title,
            Content = result.Content,
            CreatedAt = result.CreatedAt,
            IsPublished = result.IsPublished,
            UserId = result.UserId,
            OrganizationUnitId = result.OrganizationUnitId
        };
    }
}
