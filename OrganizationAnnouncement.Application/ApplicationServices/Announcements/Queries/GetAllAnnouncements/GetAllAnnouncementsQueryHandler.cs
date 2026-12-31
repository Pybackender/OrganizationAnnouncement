using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;
using OrganizationAnnouncement.Application.Common.Exceptions;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAllAnnouncements;

public class GetAllAnnouncementsQueryHandler : IRequestHandler<GetAllAnnouncementsQuery, GetAllAnnouncementsQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllAnnouncementsQueryHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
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

        if (_currentUser.Role != "Admin" &&
            _currentUser.Role != "Manager" &&
            _currentUser.Role != "User")
        {
            throw new ForbiddenException("Invalid role");
        }

        var result = await _unitOfWork.Announcements.GetAllAsync(
            query.Title,
            query.IsPublished,
            query.OrganizationUnitId,
            query.FromDate,
            query.ToDate,
            query.IsRead,
            _currentUser.UserId,
            _currentUser.Role);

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
