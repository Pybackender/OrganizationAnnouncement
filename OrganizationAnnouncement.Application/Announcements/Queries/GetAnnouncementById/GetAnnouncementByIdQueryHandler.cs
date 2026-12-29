using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;
using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Announcements.Queries;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById;

public class GetAnnouncementByIdQueryHandler : IRequestHandler<GetAnnouncementByIdQuery, GetAnnouncementByIdQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public GetAnnouncementByIdQueryHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository)
    {
        _currentUser = currentUser;
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public Task<GetAnnouncementByIdQueryResponse> Handle(
        GetAnnouncementByIdQuery request,
        CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetAnnouncementByIdQueryResponse> HandleAsync(
        GetAnnouncementByIdQuery query)
    {
        var result = await _repository.GetByIdAsync(query.Id);

        if (result == null)
            throw new NotFoundException("Announcement not found");

        if (_currentUser.Role == "Admin")
        {
            // Admin can see all announcements.
        }
        else if (_currentUser.Role == "Manager")
        {
            var organizationUnit =
                await _organizationUnitRepository.GetByIdAsync(
                    result.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            var hasAccess = await _organizationUnitRepository
                .IsUnitManagedByUserAsync(
                    result.OrganizationUnitId,
                    _currentUser.UserId);

            if (!hasAccess)
                throw new ForbiddenException("Access denied");
        }
        else if (_currentUser.Role == "User")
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
