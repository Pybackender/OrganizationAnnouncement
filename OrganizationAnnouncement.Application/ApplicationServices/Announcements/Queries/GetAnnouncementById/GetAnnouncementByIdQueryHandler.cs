using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;
using OrganizationAnnouncement.Application.Common.Exceptions;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementById;

public class GetAnnouncementByIdQueryHandler : IRequestHandler<GetAnnouncementByIdQuery, GetAnnouncementByIdQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetAnnouncementByIdQueryHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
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
        var result = await _unitOfWork.Announcements
            .GetByIdWithAccessAsync(
                query.Id,
                _currentUser.UserId,
                _currentUser.Role);

        if (result == null)
            throw new NotFoundException("Announcement not found");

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
